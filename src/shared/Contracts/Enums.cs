namespace EsportsTrainingAnalysis.Contracts;

/// <summary>训练项目（需求 4.1）。</summary>
public enum TrainingMode
{
    /// <summary>九宫格固定靶。</summary>
    FixedTarget = 0,

    /// <summary>移动靶。</summary>
    MovingTarget = 1,

    /// <summary>反应靶。</summary>
    ReactionTarget = 2
}

/// <summary>session 结束方式（需求 4.2）。</summary>
public enum EndMode
{
    /// <summary>倒计时模式：训练时间 30–300 秒。</summary>
    Countdown = 0,

    /// <summary>目标数量模式：目标数量 20–1000。</summary>
    TargetCount = 1
}

/// <summary>session 状态（需求 3.3）。</summary>
public enum SessionStatus
{
    /// <summary>进行中。</summary>
    InProgress = 0,

    /// <summary>有效成绩：标准模式且联网完成，可参与全局排行。</summary>
    Valid = 1,

    /// <summary>本地成绩：断网产生或使用非标准参数，仅进入本地排行。</summary>
    Local = 2,

    /// <summary>无效成绩：不具备有效成绩资格，仅保留在本地历史。</summary>
    Invalid = 3,

    /// <summary>已上传：有效成绩已成功上传服务器。</summary>
    Uploaded = 4
}

/// <summary>成绩上传状态（需求 7.3）。</summary>
public enum UploadState
{
    /// <summary>尚未上传。</summary>
    NotUploaded = 0,

    /// <summary>等待手动或自动上传。</summary>
    Pending = 1,

    /// <summary>上传成功。</summary>
    Uploaded = 2
}

/// <summary>移动靶轨迹类型（需求 5.2.4）。</summary>
public enum TrajectoryType
{
    /// <summary>随机折线。</summary>
    RandomPolyline = 0,

    /// <summary>固定折线。</summary>
    FixedPolyline = 1,

    /// <summary>随机贝塞尔曲线。</summary>
    RandomBezier = 2
}

/// <summary>无效 session 失效原因（决策记录 决策 4）。</summary>
public enum InvalidReason
{
    /// <summary>无失效原因（有效 session 使用）。</summary>
    None = 0,

    /// <summary>训练过程中发生过暂停（需求 4.5.4）。</summary>
    Paused = 1,

    /// <summary>用户主动放弃，未完成本次 session。</summary>
    Aborted = 2,

    /// <summary>训练参数越界或配置不完整。</summary>
    InvalidConfig = 3,

    /// <summary>数据记录不完整或不一致，无法形成有效成绩。</summary>
    DataCorrupted = 4
}

/// <summary>排行榜指标排序方向（需求 8.4）。</summary>
public enum SortDirection
{
    /// <summary>数值越高越靠前（目标数量、点击频率、点击率、覆盖率）。</summary>
    Descending = 0,

    /// <summary>数值越低越靠前（训练用时、平均反应耗时）。</summary>
    Ascending = 1
}

/// <summary>排行榜指标键（需求 8.2）。</summary>
public enum LeaderboardMetric
{
    /// <summary>完成目标数量（倒计时模式排序数据）。</summary>
    TargetCount = 0,

    /// <summary>完成目标所用训练时间（目标数量模式排序数据）。</summary>
    TrainingTime = 1,

    /// <summary>全部点击频率。</summary>
    TotalClickFrequency = 2,

    /// <summary>有效点击频率。</summary>
    ValidClickFrequency = 3,

    /// <summary>有效点击率。</summary>
    ValidClickRate = 4,

    /// <summary>平均反应耗时（毫秒）。</summary>
    AverageReactionMs = 5,

    /// <summary>准心覆盖率。</summary>
    CrosshairCoverage = 6
}
