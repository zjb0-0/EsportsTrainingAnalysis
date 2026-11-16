using EsportsTrainingAnalysis.Domain.Rules;
using Xunit;

namespace EsportsTrainingAnalysis.Server.UnitTests.Rules;

public class MetricsCalculatorTests
{
    private const double Tolerance = 1e-9;

    [Fact]
    public void Calculate_ValidInputs_ProducesExpectedMetrics()
    {
        var metrics = MetricsCalculator.Calculate(totalClicks: 10, validClicks: 7, effectiveTrainingSeconds: 10);

        Assert.Equal(10, metrics.TotalClicks);
        Assert.Equal(7, metrics.ValidClicks);
        Assert.Equal(3, metrics.InvalidClicks);
        Assert.Equal(1.0, metrics.TotalClickFrequency, Tolerance);
        Assert.Equal(0.7, metrics.ValidClickFrequency, Tolerance);
        Assert.Equal(0.7, metrics.ValidClickRate, Tolerance);
    }

    [Fact]
    public void Calculate_ZeroEffectiveTime_FrequenciesAreZeroButRateStillComputed()
    {
        var metrics = MetricsCalculator.Calculate(totalClicks: 5, validClicks: 4, effectiveTrainingSeconds: 0);

        Assert.Equal(0, metrics.TotalClickFrequency);
        Assert.Equal(0, metrics.ValidClickFrequency);
        Assert.Equal(0.8, metrics.ValidClickRate, Tolerance);
    }

    [Fact]
    public void Calculate_ZeroTotalClicks_RateIsZero()
    {
        var metrics = MetricsCalculator.Calculate(0, 0, 10);

        Assert.Equal(0, metrics.ValidClickRate);
    }

    [Fact]
    public void Calculate_ValidClicksExceedingTotal_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => MetricsCalculator.Calculate(totalClicks: 3, validClicks: 5, effectiveTrainingSeconds: 10));
    }

    [Fact]
    public void Coverage_OnTargetSamples_ReturnsRatio()
    {
        var samples = new List<Domain.Models.TargetSample>
        {
            new(1, true), new(2, true), new(3, true), new(4, false)
        };

        Assert.Equal(0.75, CoverageCalculator.Calculate(samples), Tolerance);
    }

    [Fact]
    public void Coverage_NoSamples_ReturnsZero()
    {
        Assert.Equal(0, CoverageCalculator.Calculate(new List<Domain.Models.TargetSample>()));
    }

    [Fact]
    public void Reaction_Summarize_AverageAndFastest()
    {
        var (average, fastest) = ReactionCalculator.Summarize(new[] { 300L, 500L, 400L });

        Assert.Equal(400, average!.Value, Tolerance);
        Assert.Equal(300, fastest);
    }

    [Fact]
    public void Reaction_Empty_ReturnsNull()
    {
        var (average, fastest) = ReactionCalculator.Summarize(new List<long>());

        Assert.Null(average);
        Assert.Null(fastest);
    }
}
