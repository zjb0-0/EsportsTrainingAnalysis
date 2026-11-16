using EsportsTrainingAnalysis.Contracts;
using EsportsTrainingAnalysis.Domain.Models;
using EsportsTrainingAnalysis.Domain.Rules;

namespace EsportsTrainingAnalysis.Application.Mapping;

/// <summary>在契约 DTO 与领域对象之间映射；指标由服务端依据原始记录重算（需求 10.1）。</summary>
public static class SessionMapper
{
    public static TrainingSession ToDomain(string userId, string sessionId, SessionSubmissionDto dto)
    {
        var config = ToDomain(dto.Config);

        var clicks = dto.Clicks
            .Select(c => new ClickRecord(c.TimestampMs, c.IsValid, c.X, c.Y))
            .ToList();

        var reactions = dto.Reactions
            .Select(r => new ReactionRecord(r.TargetShownMs, r.ClickedMs, r.ReactionMs))
            .ToList();

        var samples = dto.Samples
            .Select(s => new TargetSample(s.TimestampMs, s.CrosshairOnTarget))
            .ToList();

        int totalClicks = clicks.Count;
        int validClicks = clicks.Count(c => c.IsValid);
        var clickMetrics = MetricsCalculator.Calculate(totalClicks, validClicks, dto.EffectiveTrainingSeconds);

        var (averageReaction, fastestReaction) = ReactionCalculator.Summarize(
            reactions.Select(r => r.ReactionMs).ToList());

        double coverage = CoverageCalculator.Calculate(samples);

        bool hasValidResult = dto.EffectiveTrainingSeconds > 0 && totalClicks > 0;
        var (status, reason) = SessionRules.ResolveStatus(
            wasPaused: dto.WasPaused,
            wasOnline: dto.WasOnline,
            isStandardMode: dto.Config.IsStandardMode,
            hasValidResult);

        var session = new TrainingSession(
            sessionId,
            userId,
            config,
            dto.StartedMs,
            dto.EndedMs,
            dto.EffectiveTrainingSeconds,
            dto.WasPaused,
            dto.WasOnline,
            clicks,
            reactions,
            samples,
            status,
            reason,
            UploadState.NotUploaded)
        {
            ClickMetrics = clickMetrics,
            AverageReactionMs = averageReaction,
            FastestReactionMs = fastestReaction,
            CrosshairCoverage = coverage,
            HitCount = dto.HitCount
        };

        return session;
    }

    public static SessionConfiguration ToDomain(TrainingConfigDto dto) => new(
        dto.Mode,
        dto.EndMode,
        dto.CountdownSeconds,
        dto.TargetCount,
        dto.TargetSizeRatio,
        dto.AreaX,
        dto.AreaY,
        dto.AreaWidth,
        dto.AreaHeight,
        dto.TargetSpeedPxPerSec,
        dto.ReactionHideMs,
        dto.SampleFrequencyHz,
        dto.Trajectory,
        dto.IsStandardMode,
        dto.StandardConfigVersion);

    public static SessionSummaryDto ToSummary(TrainingSession session) => new()
    {
        SessionId = session.SessionId,
        Mode = session.Config.Mode,
        EndMode = session.Config.EndMode,
        Config = ToDto(session.Config),
        StartedMs = session.StartedMs,
        EndedMs = session.EndedMs,
        EffectiveTrainingSeconds = session.EffectiveTrainingSeconds,
        Status = session.Status,
        InvalidReason = session.InvalidReason,
        UploadState = session.UploadState,
        StandardConfigVersion = session.Config.StandardConfigVersion,
        ClickMetrics = session.ClickMetrics is null
            ? null
            : new ClickMetricsDto
            {
                TotalClicks = session.ClickMetrics.TotalClicks,
                ValidClicks = session.ClickMetrics.ValidClicks,
                InvalidClicks = session.ClickMetrics.InvalidClicks,
                TotalClickFrequency = session.ClickMetrics.TotalClickFrequency,
                ValidClickFrequency = session.ClickMetrics.ValidClickFrequency,
                ValidClickRate = session.ClickMetrics.ValidClickRate
            },
        AverageReactionMs = session.AverageReactionMs,
        FastestReactionMs = session.FastestReactionMs,
        CrosshairCoverage = session.CrosshairCoverage,
        HitCount = session.HitCount
    };

    public static TrainingConfigDto ToDto(SessionConfiguration config) => new()
    {
        Mode = config.Mode,
        EndMode = config.EndMode,
        CountdownSeconds = config.CountdownSeconds,
        TargetCount = config.TargetCount,
        TargetSizeRatio = config.TargetSizeRatio,
        AreaX = config.AreaX,
        AreaY = config.AreaY,
        AreaWidth = config.AreaWidth,
        AreaHeight = config.AreaHeight,
        TargetSpeedPxPerSec = config.TargetSpeedPxPerSec,
        ReactionHideMs = config.ReactionHideMs,
        SampleFrequencyHz = config.SampleFrequencyHz,
        Trajectory = config.Trajectory,
        IsStandardMode = config.IsStandardMode,
        StandardConfigVersion = config.StandardConfigVersion
    };
}
