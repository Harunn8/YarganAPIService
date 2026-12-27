using System.Text.Json.Serialization;

namespace GhostPassSimulator.Core;

// Satops API'deki SatopsApplication/GhostPass/GhostPassModels.cs ile aynı sözleşme.

[JsonConverter(typeof(JsonStringEnumConverter<GhostPhase>))]
public enum GhostPhase { Planned, Running, Completed, Cancelled, Failed }

public enum PassStatus { SelectTracking, Queued, Tracking, Completed, Failed, Canceled, Skipped }

public record GhostCandidate(string Name, string Source, DateTime AosUtc, DateTime LosUtc, double MaxElevation, bool IsImportant);

public record GhostTriggerPass(string Name, DateTime AosUtc, DateTime LosUtc, double MaxElevation, bool IsImportant);

public record GhostTrigger(IReadOnlyList<GhostTriggerPass> Passes, int? StartInSeconds, double Speed);

public record GhostTrackPoint(double T, double Azimuth, double Elevation, double RangeKm, double DopplerFactor);

public record GhostPass(
    Guid Id, string Name, double MaxElevation, bool IsImportant, DateTime OriginalAosUtc, DateTime OriginalLosUtc,
    DateTime SetupAtUtc, DateTime AosUtc, DateTime LosUtc, PassStatus Status, string? Note, string TrackSource,
    IReadOnlyList<GhostTrackPoint> Track);

public record GhostSession(
    Guid Id, GhostPhase Phase, DateTime TriggeredAtUtc, int SetupSeconds, double Speed, bool RealTime,
    bool SimulatorOnline, IReadOnlyList<GhostPass> Passes);

public record GhostCommand(DateTime AtUtc, string Device, string Command, string Response, string Description, bool Success);

public record GhostTelemetry(DateTime AtUtc, double Azimuth, double Elevation, bool SspaOn, double SspaPowerDbm, bool ModemLocked, double? SnrDb);

public record GhostReport
{
    public Guid? PassId { get; init; }
    public PassStatus? Status { get; init; }
    public string? Note { get; init; }
    public IReadOnlyList<GhostCommand> Commands { get; init; } = [];
    public GhostTelemetry? Telemetry { get; init; }
}
