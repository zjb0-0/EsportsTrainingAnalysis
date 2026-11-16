using EsportsTrainingAnalysis.Domain.Models;

namespace EsportsTrainingAnalysis.Domain.Rules;

/// <summary>
/// 通用点击指标计算（需求 6.2）。纯函数，不依赖时间、UI 或数据库。
/// </summary>
public static class MetricsCalculator
{
    /// <summary>
    /// 计算全部/有效/无效点击与频率、点击率。
    /// </summary>
    /// <param name="totalClicks">全部点击次数。</param>
    /// <param name="validClicks">有效点击次数。</param>
    /// <param name="effectiveTrainingSeconds">有效训练时间（秒）。</param>
    /// <exception cref="ArgumentOutOfRangeException">有效点击数大于总点击数，或时间为负。</exception>
    public static ClickMetrics Calculate(int totalClicks, int validClicks, double effectiveTrainingSeconds)
    {
        if (validClicks > totalClicks)
        {
            throw new ArgumentOutOfRangeException(nameof(validClicks), "有效点击次数不能大于全部点击次数。");
        }

        if (effectiveTrainingSeconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(effectiveTrainingSeconds), "有效训练时间不能为负。");
        }

        int invalidClicks = totalClicks - validClicks;

        double totalFrequency = effectiveTrainingSeconds > 0
            ? totalClicks / effectiveTrainingSeconds
            : 0;

        double validFrequency = effectiveTrainingSeconds > 0
            ? validClicks / effectiveTrainingSeconds
            : 0;

        double validRate = totalClicks > 0
            ? (double)validClicks / totalClicks
            : 0;

        return new ClickMetrics(
            totalClicks,
            validClicks,
            invalidClicks,
            Math.Round(totalFrequency, 4),
            Math.Round(validFrequency, 4),
            Math.Round(validRate, 4));
    }
}

/// <summary>反应靶指标计算（需求 5.3、6.3）。</summary>
public static class ReactionCalculator
{
    /// <summary>计算平均反应耗时与最快反应耗时；无有效记录时返回 null。</summary>
    public static (double? AverageMs, long? FastestMs) Summarize(IReadOnlyList<long> reactionMs)
    {
        if (reactionMs is null || reactionMs.Count == 0)
        {
            return (null, null);
        }

        double average = Math.Round(reactionMs.Average(), 2);
        long fastest = reactionMs.Min();
        return (average, fastest);
    }
}

/// <summary>移动靶准心覆盖率计算（需求 5.2.7）。</summary>
public static class CoverageCalculator
{
    /// <summary>覆盖率 = 位于目标覆盖范围内的采样点数 / 总采样点数；无采样时返回 0。</summary>
    public static double Calculate(IReadOnlyList<TargetSample> samples)
    {
        if (samples is null || samples.Count == 0)
        {
            return 0;
        }

        int onTarget = samples.Count(s => s.CrosshairOnTarget);
        return Math.Round((double)onTarget / samples.Count, 4);
    }
}
