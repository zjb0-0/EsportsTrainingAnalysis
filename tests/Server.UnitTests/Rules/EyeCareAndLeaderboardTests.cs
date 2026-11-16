using EsportsTrainingAnalysis.Contracts;
using EsportsTrainingAnalysis.Domain.Rules;
using Xunit;

namespace EsportsTrainingAnalysis.Server.UnitTests.Rules;

public class LeaderboardRulesTests
{
    private static List<LeaderboardCandidate> Samples() => new()
    {
        new("u1", "Alice", 80, "s1", "std-1.0.0"),
        new("u2", "Bob", 95, "s2", "std-1.0.0"),
        new("u3", "Carol", 95, "s3", "std-1.0.0"),
        new("u4", "Dave", 60, "s4", "std-1.0.0")
    };

    [Fact]
    public void Rank_Descending_HigherFirstAndTiesShareRank()
    {
        var ranked = LeaderboardRules.Rank(Samples(), SortDirection.Descending);

        Assert.Equal(4, ranked.Count);
        Assert.Equal(1, ranked[0].Rank);
        Assert.Equal(1, ranked[1].Rank); // 并列第 1
        Assert.Equal(3, ranked[2].Rank); // 顺延第 3
        Assert.Equal(4, ranked[3].Rank);
        Assert.Equal("Bob", ranked[0].Username);
    }

    [Fact]
    public void Rank_Ascending_LowerFirst()
    {
        var ranked = LeaderboardRules.Rank(Samples(), SortDirection.Ascending);

        Assert.Equal("Dave", ranked[0].Username);
        Assert.Equal(60, ranked[0].MetricValue);
    }
}

public class EyeCareRulesTests
{
    [Fact]
    public void NeedsRest_AfterReachingThreshold()
    {
        var tracker = new EyeCareTracker();
        tracker.AddTraining(29 * 60);
        Assert.False(tracker.NeedsRest);

        tracker.AddTraining(60);
        Assert.True(tracker.NeedsRest);
    }

    [Fact]
    public void Threshold_OutOfRange_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new EyeCareTracker(thresholdSeconds: 10 * 60));
        Assert.Throws<ArgumentOutOfRangeException>(() => new EyeCareTracker(thresholdSeconds: 90 * 60));
    }

    [Fact]
    public void Rest_RequiredDuration_ResetsAccumulatedTime()
    {
        var tracker = new EyeCareTracker();
        tracker.AddTraining(30 * 60);
        Assert.True(tracker.NeedsRest);

        tracker.RecordRest(5 * 60);
        Assert.False(tracker.NeedsRest);
        Assert.Equal(0, tracker.AccumulatedSeconds);
    }

    [Fact]
    public void ResumeAfterClose_LongerThanFiveMinutes_Resets()
    {
        var tracker = new EyeCareTracker();
        tracker.AddTraining(20 * 60);

        tracker.ResumeAfterClose(closedSeconds: 6 * 60);
        Assert.Equal(0, tracker.AccumulatedSeconds);
    }

    [Fact]
    public void ResumeAfterClose_WithinFiveMinutes_KeepsAccumulated()
    {
        var tracker = new EyeCareTracker();
        tracker.AddTraining(20 * 60);

        tracker.ResumeAfterClose(closedSeconds: 4 * 60);
        Assert.Equal(20 * 60, tracker.AccumulatedSeconds, 1e-6);
    }

    [Fact]
    public void EffectiveTime_SubtractsNonTrainingPhases()
    {
        double effective = EffectiveTimeCalculator.Calculate(
            totalElapsedSeconds: 100,
            preparationSeconds: 5,
            countdownSeconds: 3,
            pausedSeconds: 2,
            resultDisplaySeconds: 5);

        Assert.Equal(85, effective, 1e-9);
    }

    [Fact]
    public void EffectiveTime_NeverNegative()
    {
        double effective = EffectiveTimeCalculator.Calculate(10, 5, 5, 5, 5);
        Assert.Equal(0, effective);
    }
}
