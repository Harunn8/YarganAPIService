using System.Globalization;

namespace GhostPassSimulator.Core;

/// <summary>
/// Hayalet ACU, SSPA ve modem. Komutları yalnızca metin olarak üretir; soket, seri port ya da SNMP bağlantısı yoktur.
/// </summary>
public class GhostStation(SimulatorSettings settings, Func<DateTime> utcNow, Action<GhostCommand> onCommand)
{
    public double Azimuth { get; private set; } = settings.StowAzimuth;
    public double Elevation { get; private set; } = settings.StowElevation;
    public bool SspaOn { get; private set; }
    public bool ModemLocked { get; private set; }
    public double? SnrDb { get; private set; }

    public void Prepare(GhostTrackPoint start)
    {
        Send("ACU", "STATUS?", "READY", "Anten durumu soruldu");
        Azimuth = start.Azimuth;
        Elevation = Math.Max(start.Elevation, 0);
        Send("ACU", F($"SLEW AZ={Azimuth:0.00} EL={Elevation:0.00}"), "ON POSITION", "Anten AOS noktasına çevrildi");
        Send("MODEM", F($"SET RX={settings.DownlinkMhz:0.000}MHz TX={settings.UplinkMhz:0.000}MHz SR={settings.SymbolRateKsps:0}ksps"), "OK", "Modem frekansları ayarlandı");
        Send("SSPA", "RF OFF", "RF=OFF", "SSPA yayını kapalı tutuluyor");
        Send("SSPA", F($"SET POWER={settings.SspaPowerDbm:0.0}dBm"), "STANDBY", "SSPA çıkış gücü ayarlandı");
    }

    public void Acquire()
    {
        Send("ACU", "TRACK ON", "TRACKING", "Uydu takibi başladı");
        Send("MODEM", "RX ENABLE", "SEARCHING", "Modem sinyal arıyor");
    }

    /// <summary>Anteni günceller. <paramref name="log"/> verilirse yönlendirme ve Doppler komutları da kaydedilir.</summary>
    public void Track(GhostTrackPoint point, bool log)
    {
        Azimuth = point.Azimuth;
        Elevation = point.Elevation;

        if (!ModemLocked)
        {
            ModemLocked = true;
            Send("MODEM", "LOCK?", "LOCKED", "Modem sinyale kilitlendi");
        }

        SnrDb = Math.Round(14 + 20 * Math.Log10(1000 / Math.Max(point.RangeKm, 200)), 1);

        if (!SspaOn && point.Elevation >= settings.TransmitMinElevation)
        {
            SspaOn = true;
            Send("SSPA", "RF ON", "RF=ON", "SSPA yayını açıldı");
        }
        else if (SspaOn && point.Elevation < settings.TransmitMinElevation) TransmitOff();

        if (!log) return;

        Send("ACU", F($"POINT AZ={point.Azimuth:0.00} EL={point.Elevation:0.00}"), "OK", "Anten uyduyu izliyor");
        Send("MODEM", F($"SET RX DOPPLER={settings.DownlinkMhz * 1000 * point.DopplerFactor:+0.0;-0.0;0.0}kHz"), F($"LOCKED SNR={SnrDb:0.0}dB"), "Doppler düzeltmesi yapıldı");
    }

    /// <summary>Geçiş sonu ya da iptal. Yayın her zaman anten hareketinden önce kapanır.</summary>
    public void Shutdown()
    {
        if (SspaOn) TransmitOff();
        ModemLocked = false;
        SnrDb = null;
        Send("MODEM", "RX DISABLE", "IDLE", "Modem alımı kapatıldı");
        Send("ACU", "TRACK OFF", "STOPPED", "Uydu takibi bitti");
        Azimuth = settings.StowAzimuth;
        Elevation = settings.StowElevation;
        Send("ACU", F($"STOW AZ={Azimuth:0.00} EL={Elevation:0.00}"), "STOWED", "Anten park konumuna alındı");
    }

    public GhostTelemetry Telemetry() => new(utcNow(), Azimuth, Elevation, SspaOn, SspaOn ? settings.SspaPowerDbm : 0, ModemLocked, SnrDb);

    private void TransmitOff()
    {
        SspaOn = false;
        Send("SSPA", "RF OFF", "RF=OFF", "SSPA yayını kapatıldı");
    }

    private void Send(string device, string command, string response, string description) =>
        onCommand(new GhostCommand(utcNow(), device, command, response, description, true));

    private static string F(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
