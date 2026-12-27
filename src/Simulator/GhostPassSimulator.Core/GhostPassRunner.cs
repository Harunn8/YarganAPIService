using System.Threading.Channels;

namespace GhostPassSimulator.Core;

public enum RunnerState { Waiting, Preparing, WaitingAos, Tracking, Finished, Stopped }

/// <param name="TargetUtc">Geri sayımın hedefi (hazırlık, AOS ya da LOS).</param>
public record RunnerProgress(RunnerState State, GhostPass? Pass, DateTime? TargetUtc);

/// <summary>Planlanan geçişleri sırayla bekler, AOS gelince hayalet geçişi oynatır ve her adımı API'ye bildirir.</summary>
public class GhostPassRunner(IGhostReporter reporter, SimulatorSettings settings, TimeSpan clockOffset = default)
{
    private static readonly TimeSpan TickInterval = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan HeartbeatInterval = TimeSpan.FromSeconds(4);
    private const int LogEveryTicks = 5;

    private readonly Channel<GhostReport> _outbox = Channel.CreateUnbounded<GhostReport>();
    private readonly CancellationTokenSource _remoteStop = new();

    public event Action<RunnerProgress>? Progress;
    public event Action<GhostPass, GhostCommand>? Command;
    public event Action<GhostPass, GhostTelemetry>? Telemetry;
    public event Action<GhostPass, PassStatus, string?>? StatusChanged;
    public event Action<string>? Warning;

    public DateTime UtcNow => DateTime.UtcNow + clockOffset;

    /// <summary>Bütün geçişler bitince true, iptal edilince (buradan ya da web'den) false döner.</summary>
    public async Task<bool> RunAsync(GhostSession session, CancellationToken cancellationToken)
    {
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _remoteStop.Token);
        using var senderStop = new CancellationTokenSource();
        var sender = SendAsync(session.Id, senderStop.Token);
        var heartbeat = HeartbeatAsync(stop.Token);
        var completed = false;

        try
        {
            foreach (var pass in session.Passes.Where(x => x.Status is PassStatus.Queued or PassStatus.Tracking).OrderBy(x => x.AosUtc))
                await RunPassAsync(session, pass, stop.Token);

            completed = true;
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested)
        {
        }
        finally
        {
            _outbox.Writer.TryComplete();
            // API'ye ulaşılamıyorsa kapanış sonsuza kadar beklemesin.
            senderStop.CancelAfter(TimeSpan.FromSeconds(5));
            await sender;
            await stop.CancelAsync();
            await heartbeat;
        }

        Progress?.Invoke(new RunnerProgress(completed ? RunnerState.Finished : RunnerState.Stopped, null, null));
        return completed;
    }

    private async Task RunPassAsync(GhostSession session, GhostPass pass, CancellationToken cancellationToken)
    {
        if (UtcNow >= pass.LosUtc)
        {
            SetStatus(pass, PassStatus.Failed, "Simülatör LOS'tan önce hazır değildi");
            return;
        }

        var station = new GhostStation(settings, () => UtcNow, command =>
        {
            Command?.Invoke(pass, command);
            _outbox.Writer.TryWrite(new GhostReport { PassId = pass.Id, Commands = [command] });
        });

        Progress?.Invoke(new RunnerProgress(RunnerState.Waiting, pass, pass.SetupAtUtc));
        await WaitUntilAsync(pass.SetupAtUtc, cancellationToken);

        Progress?.Invoke(new RunnerProgress(RunnerState.Preparing, pass, pass.AosUtc));
        station.Prepare(PointAt(session, pass));
        SendTelemetry(pass, station);

        try
        {
            Progress?.Invoke(new RunnerProgress(RunnerState.WaitingAos, pass, pass.AosUtc));
            await WaitUntilAsync(pass.AosUtc, cancellationToken);

            SetStatus(pass, PassStatus.Tracking, null);
            Progress?.Invoke(new RunnerProgress(RunnerState.Tracking, pass, pass.LosUtc));
            station.Acquire();

            for (var tick = 0; UtcNow < pass.LosUtc; tick++)
            {
                station.Track(PointAt(session, pass), tick % LogEveryTicks == 0);
                SendTelemetry(pass, station);

                var remaining = pass.LosUtc - UtcNow;
                if (remaining > TimeSpan.Zero) await Task.Delay(remaining < TickInterval ? remaining : TickInterval, cancellationToken);
            }
        }
        finally
        {
            // İptalde de yayın kapatılır ve anten park edilir.
            station.Shutdown();
            SendTelemetry(pass, station);
        }

        SetStatus(pass, PassStatus.Completed, null);
    }

    private GhostTrackPoint PointAt(GhostSession session, GhostPass pass)
    {
        var t = Math.Max((UtcNow - pass.AosUtc).TotalSeconds * session.Speed, 0);
        return Interpolate(pass.Track, t);
    }

    /// <summary>Yol noktaları arasında doğrusal ara değer. Azimut kuzeyden (360/0) kısa yoldan geçer.</summary>
    public static GhostTrackPoint Interpolate(IReadOnlyList<GhostTrackPoint> track, double t)
    {
        if (track.Count == 0) return new GhostTrackPoint(t, 0, 0, 1000, 0);
        if (t <= track[0].T) return track[0];
        if (t >= track[^1].T) return track[^1];

        var i = 1;
        while (track[i].T < t) i++;

        var (a, b) = (track[i - 1], track[i]);
        var x = (t - a.T) / (b.T - a.T);
        var turn = ((b.Azimuth - a.Azimuth) % 360 + 540) % 360 - 180;

        double Mix(double from, double to) => from + (to - from) * x;

        return new GhostTrackPoint(t, Math.Round((a.Azimuth + turn * x + 360) % 360, 2), Math.Round(Mix(a.Elevation, b.Elevation), 2),
            Math.Round(Mix(a.RangeKm, b.RangeKm), 1), Mix(a.DopplerFactor, b.DopplerFactor));
    }

    private void SetStatus(GhostPass pass, PassStatus status, string? note)
    {
        StatusChanged?.Invoke(pass, status, note);
        _outbox.Writer.TryWrite(new GhostReport { PassId = pass.Id, Status = status, Note = note });
    }

    private void SendTelemetry(GhostPass pass, GhostStation station)
    {
        var telemetry = station.Telemetry();
        Telemetry?.Invoke(pass, telemetry);
        _outbox.Writer.TryWrite(new GhostReport { PassId = pass.Id, Telemetry = telemetry });
    }

    private async Task WaitUntilAsync(DateTime targetUtc, CancellationToken cancellationToken)
    {
        // Saat değişse ya da bilgisayar uyusa bile AOS kaçmasın diye kısa aralıklarla yeniden bakılır.
        while (targetUtc - UtcNow is var remaining && remaining > TimeSpan.Zero)
            await Task.Delay(remaining < TickInterval ? remaining : TickInterval, cancellationToken);

        cancellationToken.ThrowIfCancellationRequested();
    }

    private async Task HeartbeatAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (true)
            {
                _outbox.Writer.TryWrite(new GhostReport());
                await Task.Delay(HeartbeatInterval, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    /// <summary>Raporları sırayla gönderir. Bağlantı koparsa durum ve komutları saklar, eskiyen telemetriyi atar.</summary>
    private async Task SendAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        var offline = false;

        try
        {
            await foreach (var report in _outbox.Reader.ReadAllAsync(cancellationToken))
            {
                while (true)
                {
                    try
                    {
                        if (!await reporter.ReportAsync(sessionId, report, cancellationToken))
                        {
                            await _remoteStop.CancelAsync();
                            return;
                        }

                        if (offline) Warning?.Invoke("Satops API bağlantısı geri geldi.");
                        offline = false;
                        break;
                    }
                    catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException && !cancellationToken.IsCancellationRequested)
                    {
                        if (!offline) Warning?.Invoke("Satops API'ye ulaşılamıyor, yeniden deneniyor.");
                        offline = true;

                        if (report.Status is null && report.Commands.Count == 0) break;

                        await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
    }
}
