using System.Collections.Concurrent;
using GhostPassSimulator.Core;

namespace GhostPassSimulator.Tests;

public class RunnerTests
{
    private class FakeReporter : IGhostReporter
    {
        public ConcurrentQueue<GhostReport> Reports { get; } = new();
        public volatile bool Active = true;

        public Task<bool> ReportAsync(Guid sessionId, GhostReport report, CancellationToken cancellationToken)
        {
            if (Active) Reports.Enqueue(report);
            return Task.FromResult(Active);
        }

        public List<string> Commands => Reports.SelectMany(x => x.Commands).Select(x => $"{x.Device} {x.Command}").ToList();
    }

    private static GhostSession Session(double aosIn, double duration)
    {
        var aos = DateTime.UtcNow.AddSeconds(aosIn);
        var los = aos.AddSeconds(duration);
        GhostTrackPoint[] track = [new(0, 350, 2, 2000, 1e-5), new(duration / 2, 10, 60, 600, 0), new(duration, 30, 2, 2000, -1e-5)];
        var pass = new GhostPass(Guid.NewGuid(), "A", 60, false, aos, los, aos.AddSeconds(-0.5), aos, los, PassStatus.Queued, null, "tle", track);
        return new GhostSession(Guid.NewGuid(), GhostPhase.Planned, DateTime.UtcNow, 1, 1, false, true, [pass]);
    }

    [Fact]
    public async Task Pass_is_played_only_after_aos_and_devices_end_safe()
    {
        var reporter = new FakeReporter();
        var session = Session(1, 4);

        Assert.True(await new GhostPassRunner(reporter, new SimulatorSettings()).RunAsync(session, default));

        Assert.Equal([PassStatus.Tracking, PassStatus.Completed], reporter.Reports.Where(x => x.Status != null).Select(x => x.Status!.Value));
        var on = reporter.Reports.SelectMany(x => x.Commands).Single(x => x.Command == "RF ON");
        Assert.True(on.AtUtc >= session.Passes[0].AosUtc);
        var commands = reporter.Commands;
        Assert.True(commands.LastIndexOf("SSPA RF OFF") > commands.IndexOf("SSPA RF ON"));
        Assert.True(commands.LastIndexOf("SSPA RF OFF") < commands.IndexOf("ACU TRACK OFF"));
        Assert.StartsWith("ACU STOW", commands[^1]);
    }

    [Fact]
    public async Task Cancel_from_web_stops_the_simulator_and_parks_devices()
    {
        var reporter = new FakeReporter();
        var runner = new GhostPassRunner(reporter, new SimulatorSettings());
        var commands = new ConcurrentQueue<string>();
        runner.Command += (_, c) => commands.Enqueue(c.Command);
        runner.StatusChanged += (_, status, _) => { if (status == PassStatus.Tracking) reporter.Active = false; };

        Assert.False(await runner.RunAsync(Session(1, 60), default).WaitAsync(TimeSpan.FromSeconds(15)));
        Assert.StartsWith("STOW", commands.Last());
    }

    [Fact]
    public void Azimuth_crosses_north_the_short_way()
    {
        GhostTrackPoint[] track = [new(0, 350, 0, 1, 0), new(10, 10, 10, 1, 0)];

        Assert.Equal(0, GhostPassRunner.Interpolate(track, 5).Azimuth, 1);
    }
}
