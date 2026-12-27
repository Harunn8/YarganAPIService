using SatopsApplication.GhostPass;
using YarganCore.Entities;

namespace GhostPassSimulator.Tests;

public class SessionStoreTests
{
    private readonly GhostSessionStore _store = new();
    private readonly GhostPassItem _pass = new() { Id = Guid.NewGuid(), Name = "A", Status = PassStatus.Queued, LosUtc = DateTime.UtcNow.AddMinutes(5) };

    private GhostSession Start()
    {
        var session = new GhostSession { Id = Guid.NewGuid(), Phase = GhostPhase.Planned, Passes = [_pass] };
        Assert.True(_store.TryStart(session));
        return session;
    }

    [Fact]
    public void Second_trigger_is_refused_until_the_first_ends()
    {
        var session = Start();
        Assert.False(_store.TryStart(new GhostSession { Id = Guid.NewGuid(), Passes = [_pass] }));

        Assert.Equal(PassStatus.Canceled, _store.Cancel(session.Id)!.Passes[0].Status);
        Assert.Null(_store.Report(session.Id, new GhostReportModel()));
        Start();
    }

    [Fact]
    public void Status_moves_only_forward_and_completes_the_session()
    {
        var id = Start().Id;

        Assert.Equal(PassStatus.Queued, _store.Report(id, new() { PassId = _pass.Id, Status = PassStatus.Completed })!.Passes[0].Status);
        Assert.Equal(GhostPhase.Running, _store.Report(id, new() { PassId = _pass.Id, Status = PassStatus.Tracking })!.Phase);
        Assert.Equal(GhostPhase.Completed, _store.Report(id, new() { PassId = _pass.Id, Status = PassStatus.Completed })!.Phase);
    }

    [Fact]
    public void Lost_simulator_is_shown_offline_then_session_is_closed()
    {
        Start();

        _store.CheckLiveness(DateTime.UtcNow.AddSeconds(30));
        Assert.False(_store.Current!.SimulatorOnline);
        Assert.Equal(GhostPhase.Planned, _store.Current.Phase);

        _store.CheckLiveness(DateTime.UtcNow.AddMinutes(10));
        Assert.Equal(GhostPhase.Failed, _store.Current.Phase);
    }
}
