namespace EsportsTrainingAnalysis.Domain.Rules;

/// <summary>护眼与连续训练时长管理（需求 9.1、决策 6）。</summary>
public sealed class EyeCareTracker
{
    public const int DefaultThresholdSeconds = 30 * 60;
    public const int MinThresholdSeconds = 15 * 60;
    public const int MaxThresholdSeconds = 60 * 60;
    public const int RequiredRestSeconds = 5 * 60;
    public const int CloseResetSeconds = 5 * 60;

    /// <summary>触发休息的累计训练时长阈值（秒）。</summary>
    public int ThresholdSeconds { get; private set; }

    /// <summary>当前累计训练时长（秒）。</summary>
    public double AccumulatedSeconds { get; private set; }

    /// <summary>本次已休息时长（秒）。</summary>
    public double RestedSeconds { get; private set; }

    public EyeCareTracker(int? thresholdSeconds = null)
    {
        ThresholdSeconds = thresholdSeconds ?? DefaultThresholdSeconds;
        ValidateThreshold(ThresholdSeconds);
    }

    /// <summary>调整休息触发频率，范围 15–60 分钟。</summary>
    public void SetThreshold(int thresholdSeconds)
    {
        ValidateThreshold(thresholdSeconds);
        ThresholdSeconds = thresholdSeconds;
    }

    private static void ValidateThreshold(int thresholdSeconds)
    {
        if (thresholdSeconds is < MinThresholdSeconds or > MaxThresholdSeconds)
        {
            throw new ArgumentOutOfRangeException(
                nameof(thresholdSeconds),
                "休息触发频率须在 15–60 分钟之间。");
        }
    }

    /// <summary>累计一段有效训练时长。</summary>
    public void AddTraining(double seconds)
    {
        if (seconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(seconds), "训练时长不能为负。");
        }

        AccumulatedSeconds += seconds;
    }

    /// <summary>是否达到休息条件。</summary>
    public bool NeedsRest => AccumulatedSeconds >= ThresholdSeconds && RestedSeconds < RequiredRestSeconds;

    /// <summary>记录一段休息时长；满足要求后重置累计训练时间。</summary>
    public void RecordRest(double seconds)
    {
        if (seconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(seconds), "休息时长不能为负。");
        }

        RestedSeconds += seconds;
        if (RestedSeconds >= RequiredRestSeconds)
        {
            Reset();
        }
    }

    /// <summary>应用重启后根据关闭时长恢复状态：关闭超过 5 分钟计为有效休息并重置。</summary>
    public void ResumeAfterClose(double closedSeconds)
    {
        if (closedSeconds > CloseResetSeconds)
        {
            Reset();
        }
        // 关闭不超过 5 分钟：保留累计训练时间（需求 9.1.4）。
    }

    private void Reset()
    {
        AccumulatedSeconds = 0;
        RestedSeconds = 0;
    }
}

/// <summary>有效训练时间计算（需求 3.2）。</summary>
public static class EffectiveTimeCalculator
{
    /// <summary>
    /// 有效训练时间 = 总经过时长 - 准备阶段 - 倒计时准备阶段 - 暂停阶段 - 结果展示阶段。
    /// </summary>
    public static double Calculate(
        double totalElapsedSeconds,
        double preparationSeconds,
        double countdownSeconds,
        double pausedSeconds,
        double resultDisplaySeconds)
    {
        double effective = totalElapsedSeconds
            - preparationSeconds
            - countdownSeconds
            - pausedSeconds
            - resultDisplaySeconds;

        return Math.Max(0, Math.Round(effective, 4));
    }
}
