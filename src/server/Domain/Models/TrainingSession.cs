using EsportsTrainingAnalysis.Contracts;

namespace EsportsTrainingAnalysis.Domain.Models;

/// <summary>一次点击的领域记录。</summary>
public sealed record ClickRecord(long TimestampMs, bool IsValid, double X, double Y);

/// <summary>反应靶单次反应记录。</summary>
public sealed record ReactionRecord(long TargetShownMs, long ClickedMs, long ReactionMs);

/// <summary>移动靶准心采样点。</summary>
public sealed record TargetSample(long TimestampMs, bool CrosshairOnTarget);

/// <summary>通用点击指标（需求 6.2）。</summary>
public sealed record ClickMetrics(
    int TotalClicks,
    int ValidClicks,
    int InvalidClicks,
    double TotalClickFrequency,
    double ValidClickFrequency,
    double ValidClickRate);

/// <summary>一次 session 的训练配置领域模型。</summary>
public sealed record SessionConfiguration(
    TrainingMode Mode,
    EndMode EndMode,
    int? CountdownSeconds,
    int? TargetCount,
    double TargetSizeRatio,
    double AreaX,
    double AreaY,
    double AreaWidth,
    double AreaHeight,
    double? TargetSpeedPxPerSec,
    int? ReactionHideMs,
    int? SampleFrequencyHz,
    TrajectoryType? Trajectory,
    bool IsStandardMode,
    string? StandardConfigVersion);

/// <summary>session 聚合根：保存配置、原始记录、状态与指标。</summary>
public sealed class TrainingSession
{
    public string SessionId { get; }

    public string UserId { get; }

    public SessionConfiguration Config { get; }

    public long StartedMs { get; }

    public long EndedMs { get; }

    /// <summary>有效训练时间（秒），已排除准备、倒计时、暂停、结果展示阶段。</summary>
    public double EffectiveTrainingSeconds { get; }

    public bool WasPaused { get; }

    public bool WasOnline { get; }

    public IReadOnlyList<ClickRecord> Clicks { get; }

    public IReadOnlyList<ReactionRecord> Reactions { get; }

    public IReadOnlyList<TargetSample> Samples { get; }

    public SessionStatus Status { get; private set; }

    public InvalidReason InvalidReason { get; private set; }

    public UploadState UploadState { get; private set; }

    public ClickMetrics? ClickMetrics { get; init; }

    public double? AverageReactionMs { get; init; }

    public long? FastestReactionMs { get; init; }

    public double? CrosshairCoverage { get; init; }

    public int? HitCount { get; init; }

    public TrainingSession(
        string sessionId,
        string userId,
        SessionConfiguration config,
        long startedMs,
        long endedMs,
        double effectiveTrainingSeconds,
        bool wasPaused,
        bool wasOnline,
        IReadOnlyList<ClickRecord> clicks,
        IReadOnlyList<ReactionRecord> reactions,
        IReadOnlyList<TargetSample> samples,
        SessionStatus status,
        InvalidReason invalidReason,
        UploadState uploadState)
    {
        SessionId = sessionId;
        UserId = userId;
        Config = config;
        StartedMs = startedMs;
        EndedMs = endedMs;
        EffectiveTrainingSeconds = effectiveTrainingSeconds;
        WasPaused = wasPaused;
        WasOnline = wasOnline;
        Clicks = clicks;
        Reactions = reactions;
        Samples = samples;
        Status = status;
        InvalidReason = invalidReason;
        UploadState = uploadState;
    }

    /// <summary>标记为已上传（仅有效/本地成绩可调用）。</summary>
    public void MarkUploaded()
    {
        if (Status == SessionStatus.Invalid)
        {
            throw new InvalidOperationException("无效 session 不允许上传。");
        }

        UploadState = UploadState.Uploaded;
        Status = SessionStatus.Uploaded;
    }
}
