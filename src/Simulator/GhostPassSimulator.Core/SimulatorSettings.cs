using System.Text.Json;

namespace GhostPassSimulator.Core;

/// <summary>appsettings.json. Frekans ve güç değerleri yalnızca ekranda görünen örnek değerlerdir.</summary>
public class SimulatorSettings
{
    public string ApiUrl { get; set; } = "http://localhost:5131";
    public double DownlinkMhz { get; set; } = 8200;
    public double UplinkMhz { get; set; } = 2050;
    public double SymbolRateKsps { get; set; } = 5000;
    public double SspaPowerDbm { get; set; } = 43;
    /// <summary>SSPA bu yüksekliğin altında yayın açmaz.</summary>
    public double TransmitMinElevation { get; set; } = 5;
    public double StowAzimuth { get; set; } = 0;
    public double StowElevation { get; set; } = 90;

    public static SimulatorSettings Load(string path) =>
        File.Exists(path)
            ? JsonSerializer.Deserialize<SimulatorSettings>(File.ReadAllText(path), JsonSerializerOptions.Web) ?? new()
            : new();
}
