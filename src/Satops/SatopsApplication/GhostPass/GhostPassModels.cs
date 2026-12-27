using System.Text.Json.Serialization;
using YarganCore.Entities;

namespace SatopsApplication.GhostPass
{
    [JsonConverter(typeof(JsonStringEnumConverter<GhostPhase>))]
    public enum GhostPhase
    {
        Planned,
        Running,
        Completed,
        Cancelled,
        Failed
    }

    /// <summary>Simülatörün seçim listesinde gösterdiği geçiş.</summary>
    public class GhostCandidateResponse
    {
        public string Name { get; set; } = string.Empty;
        /// <summary>"tracked" (takip listesi) ya da "tle" (hesaplanan geçiş).</summary>
        public string Source { get; set; } = string.Empty;
        public DateTime AosUtc { get; set; }
        public DateTime LosUtc { get; set; }
        public double MaxElevation { get; set; }
        public bool IsImportant { get; set; }
    }

    public class GhostTriggerModel
    {
        public List<GhostTriggerPassModel> Passes { get; set; } = [];

        /// <summary>null ise gerçek AOS beklenir. Değer verilirse ilk AOS bu kadar saniye sonraya alınır.</summary>
        public int? StartInSeconds { get; set; }

        /// <summary>Oynatma hızı. Gerçek AOS beklenirken 1 olmalıdır.</summary>
        public double Speed { get; set; } = 1;
    }

    public class GhostTriggerPassModel
    {
        public string Name { get; set; } = string.Empty;
        public DateTime AosUtc { get; set; }
        public DateTime LosUtc { get; set; }
        public double MaxElevation { get; set; }
        public bool IsImportant { get; set; }
    }

    public record GhostTrackPoint(double T, double Azimuth, double Elevation, double RangeKm, double DopplerFactor);

    public record GhostPassItem
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public double MaxElevation { get; init; }
        public bool IsImportant { get; init; }
        public DateTime OriginalAosUtc { get; init; }
        public DateTime OriginalLosUtc { get; init; }
        public DateTime SetupAtUtc { get; init; }
        public DateTime AosUtc { get; init; }
        public DateTime LosUtc { get; init; }
        public PassStatus Status { get; init; }
        public string? Note { get; init; }
        /// <summary>"tle" ya da TLE bulunamadığında "synthetic".</summary>
        public string TrackSource { get; init; } = "synthetic";
        /// <summary>Açılar. T, orijinal geçişte AOS'tan itibaren geçen saniyedir (hızdan etkilenmez).</summary>
        public IReadOnlyList<GhostTrackPoint> Track { get; init; } = [];
    }

    public record GhostSession
    {
        public Guid Id { get; init; }
        public GhostPhase Phase { get; init; }
        public DateTime TriggeredAtUtc { get; init; }
        public int SetupSeconds { get; init; }
        public double Speed { get; init; }
        public bool RealTime { get; init; }
        public bool SimulatorOnline { get; init; }
        public IReadOnlyList<GhostPassItem> Passes { get; init; } = [];
    }

    /// <summary>Simülatörün gönderdiği rapor. Boş rapor yalnızca "bağlıyım" anlamına gelir.</summary>
    public class GhostReportModel
    {
        public Guid? PassId { get; set; }
        public PassStatus? Status { get; set; }
        public string? Note { get; set; }
        public List<GhostCommandModel> Commands { get; set; } = [];
        public GhostTelemetryModel? Telemetry { get; set; }
    }

    public class GhostCommandModel
    {
        public DateTime AtUtc { get; set; }
        public string Device { get; set; } = string.Empty;
        public string Command { get; set; } = string.Empty;
        public string Response { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool Success { get; set; }
    }

    public class GhostTelemetryModel
    {
        public DateTime AtUtc { get; set; }
        public double Azimuth { get; set; }
        public double Elevation { get; set; }
        public bool SspaOn { get; set; }
        public double SspaPowerDbm { get; set; }
        public bool ModemLocked { get; set; }
        public double? SnrDb { get; set; }
    }

    public record GhostCommandEvent(Guid SessionId, Guid PassId, DateTime AtUtc, string Device, string Command, string Response, string Description, bool Success);

    public record GhostTelemetryEvent(Guid SessionId, Guid PassId, DateTime AtUtc, double Azimuth, double Elevation, bool SspaOn, double SspaPowerDbm, bool ModemLocked, double? SnrDb);

    public record GhostEvent(string Type, object? Data);
}
