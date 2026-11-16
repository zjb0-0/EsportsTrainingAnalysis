using EsportsTrainingAnalysis.Application.Common;
using EsportsTrainingAnalysis.Application.Sessions;
using EsportsTrainingAnalysis.Contracts;
using EsportsTrainingAnalysis.Domain.Repositories;
using EsportsTrainingAnalysis.Infrastructure.Persistence;
using Xunit;

namespace EsportsTrainingAnalysis.Server.UnitTests.Application;

public class SubmitSessionHandlerTests
{
    private static SubmitSessionHandler CreateHandler(
        out ISessionRepository sessions,
        out ILeaderboardRepository leaderboards)
    {
        sessions = new InMemorySessionRepository();
        leaderboards = new InMemoryLeaderboardRepository();
        return new SubmitSessionHandler(sessions, leaderboards);
    }

    private static SessionSubmissionDto BuildSubmission(bool online, bool standard, bool paused)
    {
        var clicks = new List<ClickRecordDto>
        {
            new() { TimestampMs = 1, IsValid = true, X = 0.5, Y = 0.5 },
            new() { TimestampMs = 2, IsValid = true, X = 0.4, Y = 0.4 },
            new() { TimestampMs = 3, IsValid = false, X = 0.1, Y = 0.1 }
        };

        return new SessionSubmissionDto
        {
            Config = new TrainingConfigDto
            {
                Mode = TrainingMode.FixedTarget,
                EndMode = EndMode.Countdown,
                CountdownSeconds = 60,
                TargetSizeRatio = 0.08,
                AreaX = 0.1, AreaY = 0.15, AreaWidth = 0.8, AreaHeight = 0.7,
                IsStandardMode = standard,
                StandardConfigVersion = standard ? "std-1.0.0" : null
            },
            StartedMs = 0,
            EndedMs = 60_000,
            EffectiveTrainingSeconds = 60,
            WasPaused = paused,
            WasOnline = online,
            Clicks = clicks
        };
    }

    [Fact]
    public async Task Submit_OnlineStandardValid_BecomesValidAndRanked()
    {
        var handler = CreateHandler(out _, out var leaderboards);

        var result = await handler.HandleAsync("u1", BuildSubmission(true, true, false), CancellationToken.None);

        Assert.Equal(SessionStatus.Valid, result.Status);
        var entries = await leaderboards.GetGlobalEntriesAsync(TrainingMode.FixedTarget, LeaderboardMetric.ValidClickRate, CancellationToken.None);
        Assert.Single(entries);
    }

    [Fact]
    public async Task Submit_Offline_BecomesLocalAndNotGloballyRanked()
    {
        var handler = CreateHandler(out _, out var leaderboards);

        var result = await handler.HandleAsync("u1", BuildSubmission(false, true, false), CancellationToken.None);

        Assert.Equal(SessionStatus.Local, result.Status);
        var entries = await leaderboards.GetGlobalEntriesAsync(TrainingMode.FixedTarget, LeaderboardMetric.ValidClickRate, CancellationToken.None);
        Assert.Empty(entries);
    }

    [Fact]
    public async Task Submit_Paused_BecomesInvalid()
    {
        var handler = CreateHandler(out _, out _);

        var result = await handler.HandleAsync("u1", BuildSubmission(true, true, true), CancellationToken.None);

        Assert.Equal(SessionStatus.Invalid, result.Status);
        Assert.Equal(InvalidReason.Paused, result.InvalidReason);
    }

    [Fact]
    public async Task Submit_InvalidConfig_ThrowsValidation()
    {
        var handler = CreateHandler(out _, out _);
        var clicks = new List<ClickRecordDto>
        {
            new() { TimestampMs = 1, IsValid = true, X = 0.5, Y = 0.5 }
        };
        var submission = new SessionSubmissionDto
        {
            Config = new TrainingConfigDto
            {
                Mode = TrainingMode.FixedTarget,
                EndMode = EndMode.Countdown,
                CountdownSeconds = 5, // 越界（<30）
                TargetSizeRatio = 0.08,
                AreaX = 0.1, AreaY = 0.15, AreaWidth = 0.8, AreaHeight = 0.7,
                IsStandardMode = true,
                StandardConfigVersion = "std-1.0.0"
            },
            StartedMs = 0,
            EndedMs = 5_000,
            EffectiveTrainingSeconds = 5,
            WasPaused = false,
            WasOnline = true,
            Clicks = clicks
        };

        await Assert.ThrowsAsync<ValidationException>(
            () => handler.HandleAsync("u1", submission, CancellationToken.None));
    }
}
