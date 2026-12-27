global using Xunit;

using SatopsApplication.GhostPass;
using YarganCore.Entities;

namespace GhostPassSimulator.Tests;

public class PlannerTests
{
    private static readonly DateTime Now = new(2026, 12, 27, 12, 0, 0, DateTimeKind.Utc);

    private static GhostTriggerPassModel Pass(string name, int aosMinute, int losMinute, bool important = false) => new()
    {
        Name = name, AosUtc = Now.AddMinutes(aosMinute), LosUtc = Now.AddMinutes(losMinute), MaxElevation = 40, IsImportant = important
    };

    private static List<GhostPassItem> Plan(int? startIn, double speed, params GhostTriggerPassModel[] passes) =>
        GhostPassPlanner.Plan(new GhostTriggerModel { Passes = [.. passes], StartInSeconds = startIn, Speed = speed }, 60, Now);

    [Fact]
    public void Single_pass_waits_for_its_real_aos()
    {
        var pass = Assert.Single(Plan(null, 1, Pass("A", 30, 40)));

        Assert.Equal(PassStatus.Queued, pass.Status);
        Assert.Equal(Now.AddMinutes(30), pass.AosUtc);
        Assert.Equal(Now.AddMinutes(29), pass.SetupAtUtc);
    }

    [Theory]
    [InlineData(true, false, "A")]
    [InlineData(false, true, "B")]
    [InlineData(false, false, "B")]
    [InlineData(true, true, "A")]
    public void Overlap_keeps_the_same_pass_as_the_real_scheduler(bool aImportant, bool bImportant, string expected)
    {
        var plan = Plan(null, 1, Pass("A", 10, 20, aImportant), Pass("B", 15, 25, bImportant));

        Assert.Equal(expected, Assert.Single(plan, x => x.Status == PassStatus.Queued).Name);
        Assert.Contains(expected, Assert.Single(plan, x => x.Status == PassStatus.Skipped).Note);
    }

    [Fact]
    public void Setup_time_counts_as_overlap()
    {
        // Aradaki 30 saniye, 60 saniyelik hazırlığa yetmez.
        var b = Pass("B", 21, 30);
        b.AosUtc = Now.AddMinutes(20).AddSeconds(30);

        Assert.Single(Plan(null, 1, Pass("A", 10, 20), b), x => x.Status == PassStatus.Skipped);
    }

    [Fact]
    public void Test_mode_moves_passes_forward_and_compresses_them_without_overlap()
    {
        var plan = Plan(10, 10, Pass("A", 60, 70), Pass("B", 300, 310));

        Assert.Equal(Now.AddSeconds(10), plan[0].AosUtc);
        Assert.Equal(TimeSpan.FromSeconds(60), plan[0].LosUtc - plan[0].AosUtc);
        Assert.True(plan[1].SetupAtUtc >= plan[0].LosUtc);
        Assert.Equal(Now.AddMinutes(300), plan[1].OriginalAosUtc);
    }
}
