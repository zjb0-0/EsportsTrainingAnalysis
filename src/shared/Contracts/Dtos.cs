namespace EsportsTrainingAnalysis.Contracts;

// 请求/响应 DTO 仅承载跨端通信数据，不包含客户端场景实现或服务端业务规则。

/// <summary>登录请求。</summary>
public sealed class LoginRequest
{
    public string Username { get; init; } = string.Empty;

    public string Password { get; init; } = string.Empty;
}

/// <summary>登录响应。</summary>
public sealed class LoginResponse
{
    public string UserId { get; init; } = string.Empty;

    public string Username { get; init; } = string.Empty;

    public string Token { get; init; } = string.Empty;
}

/// <summary>训练参数（需求 4.3、5.x）。归一化比例与坐标定义见决策记录 决策 1。</summary>
public sealed class TrainingConfigDto
{
    public TrainingMode Mode { get; init; }

    public EndMode EndMode { get; init; }

    /// <summary>倒计时模式时长（秒），范围 30–300。</summary>
    public int? CountdownSeconds { get; init; }

    /// <summary>目标数量模式目标数，范围 20–1000。</summary>
    public int? TargetCount { get; init; }

    /// <summary>目标直径占训练区域短边的比例（0.04–0.20）。</summary>
    public double TargetSizeRatio { get; init; }

    /// <summary>训练区域左上角归一化 X（0–1）。</summary>
    public double AreaX { get; init; }

    /// <summary>训练区域左上角归一化 Y（0–1）。</summary>
    public double AreaY { get; init; }

    /// <summary>训练区域宽度归一化比例（0.2–1.0）。</summary>
    public double AreaWidth { get; init; }

    /// <summary>训练区域高度归一化比例（0.2–1.0）。</summary>
    public double AreaHeight { get; init; }

    /// <summary>移动靶速度（px/s），仅移动靶。</summary>
    public double? TargetSpeedPxPerSec { get; init; }

    /// <summary>反应靶隐藏时间（毫秒），仅反应靶。</summary>
    public int? ReactionHideMs { get; init; }

    /// <summary>移动靶采样频率（Hz），仅移动靶。</summary>
    public int? SampleFrequencyHz { get; init; }

    /// <summary>轨迹类型，仅移动靶。</summary>
    public TrajectoryType? Trajectory { get; init; }

    /// <summary>本次是否使用服务器下发的标准参数。</summary>
    public bool IsStandardMode { get; init; }

    /// <summary>标准配置版本号；非标准模式为空。</summary>
    public string? StandardConfigVersion { get; init; }
}

/// <summary>一次点击记录。</summary>
public sealed class ClickRecordDto
{
    /// <summary>点击时刻（UTC epoch 毫秒）。</summary>
    public long TimestampMs { get; init; }

    /// <summary>是否命中当前目标（需求 6.1）。</summary>
    public bool IsValid { get; init; }

    /// <summary>点击位置归一化 X（0–1）。</summary>
    public double X { get; init; }

    /// <summary>点击位置归一化 Y（0–1）。</summary>
    public double Y { get; init; }
}

/// <summary>反应靶单次反应记录（需求 5.3）。</summary>
public sealed class ReactionRecordDto
{
    /// <summary>目标出现时刻（UTC epoch 毫秒）。</summary>
    public long TargetShownMs { get; init; }

    /// <summary>用户点击时刻（UTC epoch 毫秒）。</summary>
    public long ClickedMs { get; init; }

    /// <summary>反应耗时（毫秒）= 点击时间 - 出现时间。</summary>
    public long ReactionMs { get; init; }
}

/// <summary>移动靶准心采样点（需求 5.2.6/5.2.7）。</summary>
public sealed class TargetSampleDto
{
    /// <summary>采样时刻（UTC epoch 毫秒）。</summary>
    public long TimestampMs { get; init; }

    /// <summary>准心是否位于目标覆盖范围内。</summary>
    public bool CrosshairOnTarget { get; init; }
}

/// <summary>通用点击指标（需求 6.2）。</summary>
public sealed class ClickMetricsDto
{
    public int TotalClicks { get; init; }

    public int ValidClicks { get; init; }

    public int InvalidClicks { get; init; }

    /// <summary>全部点击频率（次/秒）= 全部点击次数 / 有效训练时间。</summary>
    public double TotalClickFrequency { get; init; }

    /// <summary>有效点击频率（次/秒）= 有效点击次数 / 有效训练时间。</summary>
    public double ValidClickFrequency { get; init; }

    /// <summary>有效点击率 = 有效点击次数 / 全部点击次数。</summary>
    public double ValidClickRate { get; init; }
}

/// <summary>提交一次训练 session 的请求体。</summary>
public sealed class SessionSubmissionDto
{
    public TrainingConfigDto Config { get; init; } = new();

    /// <summary>session 开始时刻（UTC epoch 毫秒）。</summary>
    public long StartedMs { get; init; }

    /// <summary>session 结束时刻（UTC epoch 毫秒）。</summary>
    public long EndedMs { get; init; }

    /// <summary>有效训练时间（秒），已排除准备、倒计时、暂停、结果展示阶段（需求 3.2）。</summary>
    public double EffectiveTrainingSeconds { get; init; }

    /// <summary>训练过程中是否发生过暂停。</summary>
    public bool WasPaused { get; init; }

    /// <summary>提交时客户端是否处于联网状态。</summary>
    public bool WasOnline { get; init; }

    public IReadOnlyList<ClickRecordDto> Clicks { get; init; } = Array.Empty<ClickRecordDto>();

    public IReadOnlyList<ReactionRecordDto> Reactions { get; init; } = Array.Empty<ReactionRecordDto>();

    public IReadOnlyList<TargetSampleDto> Samples { get; init; } = Array.Empty<TargetSampleDto>();

    public ClickMetricsDto? ClickMetrics { get; init; }

    /// <summary>反应靶：平均反应耗时（毫秒）。</summary>
    public double? AverageReactionMs { get; init; }

    /// <summary>反应靶：最快反应耗时（毫秒）。</summary>
    public long? FastestReactionMs { get; init; }

    /// <summary>移动靶：准心覆盖率（0–1）。</summary>
    public double? CrosshairCoverage { get; init; }

    /// <summary>固定靶：目标命中次数。</summary>
    public int? HitCount { get; init; }
}

/// <summary>历史记录摘要（需求 7.1）。</summary>
public sealed class SessionSummaryDto
{
    public string SessionId { get; init; } = string.Empty;

    public TrainingMode Mode { get; init; }

    public EndMode EndMode { get; init; }

    public TrainingConfigDto? Config { get; init; }

    public long StartedMs { get; init; }

    public long EndedMs { get; init; }

    public double EffectiveTrainingSeconds { get; init; }

    public SessionStatus Status { get; init; }

    public InvalidReason InvalidReason { get; init; }

    public UploadState UploadState { get; init; }

    public string? StandardConfigVersion { get; init; }

    public ClickMetricsDto? ClickMetrics { get; init; }

    public double? AverageReactionMs { get; init; }

    public long? FastestReactionMs { get; init; }

    public double? CrosshairCoverage { get; init; }

    public int? HitCount { get; init; }
}

/// <summary>排行榜条目（需求 8.2）。</summary>
public sealed class LeaderboardEntryDto
{
    public int Rank { get; init; }

    public string UserId { get; init; } = string.Empty;

    public string Username { get; init; } = string.Empty;

    /// <summary>排序指标值。</summary>
    public double MetricValue { get; init; }

    public string SessionId { get; init; } = string.Empty;

    public string StandardConfigVersion { get; init; } = string.Empty;
}

/// <summary>某一训练项目的标准模式参数（需求 8.1）。</summary>
public sealed class StandardConfigDto
{
    public TrainingMode Mode { get; init; }

    public string Version { get; init; } = string.Empty;

    public TrainingConfigDto Config { get; init; } = new();
}
