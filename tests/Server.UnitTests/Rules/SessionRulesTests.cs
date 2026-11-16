using EsportsTrainingAnalysis.Contracts;
using EsportsTrainingAnalysis.Domain.Rules;
using Xunit;

namespace EsportsTrainingAnalysis.Server.UnitTests.Rules;

public class SessionRulesTests
{
    [Fact]
    public void Resolve_OnlineStandardValid_IsValid()
    {
        var (status, reason) = SessionRules.ResolveStatus(
            wasPaused: false, wasOnline: true, isStandardMode: true, hasValidResult: true);

        Assert.Equal(SessionStatus.Valid, status);
        Assert.Equal(InvalidReason.None, reason);
    }

    [Fact]
    public void Resolve_Offline_IsLocal()
    {
        var (status, reason) = SessionRules.ResolveStatus(
            wasPaused: false, wasOnline: false, isStandardMode: true, hasValidResult: true);

        Assert.Equal(SessionStatus.Local, status);
        Assert.Equal(InvalidReason.None, reason);
    }

    [Fact]
    public void Resolve_NonStandard_IsLocal()
    {
        var (status, _) = SessionRules.ResolveStatus(
            wasPaused: false, wasOnline: true, isStandardMode: false, hasValidResult: true);

        Assert.Equal(SessionStatus.Local, status);
    }

    [Fact]
    public void Resolve_Paused_IsInvalidWithPausedReason()
    {
        var (status, reason) = SessionRules.ResolveStatus(
            wasPaused: true, wasOnline: true, isStandardMode: true, hasValidResult: true);

        Assert.Equal(SessionStatus.Invalid, status);
        Assert.Equal(InvalidReason.Paused, reason);
    }

    [Fact]
    public void Resolve_NoValidResult_IsInvalidAborted()
    {
        var (status, reason) = SessionRules.ResolveStatus(
            wasPaused: false, wasOnline: true, isStandardMode: true, hasValidResult: false);

        Assert.Equal(SessionStatus.Invalid, status);
        Assert.Equal(InvalidReason.Aborted, reason);
    }

    [Theory]
    [InlineData(SessionStatus.Valid, true)]
    [InlineData(SessionStatus.Uploaded, true)]
    [InlineData(SessionStatus.Local, false)]
    [InlineData(SessionStatus.Invalid, false)]
    public void GloballyRanked_OnlyValidOrUploaded(SessionStatus status, bool expected)
    {
        Assert.Equal(expected, SessionRules.IsGloballyRanked(status));
        Assert.Equal(!(status == SessionStatus.Invalid), SessionRules.CanUpload(status));
    }

    [Fact]
    public void Select_ExcludesLastHitAndOccupied()
    {
        var random = new Random(42);
        for (int i = 0; i < 50; i++)
        {
            int picked = FixedTargetSelector.Select(lastHitIndex: 3, occupiedIndex: 5, random);
            Assert.NotEqual(3, picked);
            Assert.NotEqual(5, picked);
            Assert.InRange(picked, 0, FixedTargetSelector.GridSize - 1);
        }
    }
}
