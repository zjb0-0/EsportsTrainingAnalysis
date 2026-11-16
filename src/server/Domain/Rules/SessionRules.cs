using EsportsTrainingAnalysis.Contracts;
using EsportsTrainingAnalysis.Domain.Models;

namespace EsportsTrainingAnalysis.Domain.Rules;

/// <summary>
/// session 状态判定与排行榜资格规则（需求 3.3、4.5、7.2、8.3）。
/// </summary>
public static class SessionRules
{
    /// <summary>
    /// 根据训练过程事实解析 session 状态与失效原因。
    /// </summary>
    /// <param name="wasPaused">训练中是否发生过暂停。</param>
    /// <param name="wasOnline">提交时是否联网。</param>
    /// <param name="isStandardMode">是否使用标准模式参数。</param>
    /// <param name="hasValidResult">是否形成可计分的有效结果。</param>
    public static (SessionStatus Status, InvalidReason Reason) ResolveStatus(
        bool wasPaused,
        bool wasOnline,
        bool isStandardMode,
        bool hasValidResult)
    {
        if (!hasValidResult)
        {
            return (SessionStatus.Invalid, InvalidReason.Aborted);
        }

        // 只要发生过暂停，本次训练成绩即记为无效（需求 4.5.4）。
        if (wasPaused)
        {
            return (SessionStatus.Invalid, InvalidReason.Paused);
        }

        // 断网产生的成绩、或使用非标准参数的成绩记为本地成绩（需求 8.3）。
        if (!wasOnline || !isStandardMode)
        {
            return (SessionStatus.Local, InvalidReason.None);
        }

        return (SessionStatus.Valid, InvalidReason.None);
    }

    /// <summary>是否具备全局排行榜资格：仅有效成绩或已上传成绩（需求 8.3）。</summary>
    public static bool IsGloballyRanked(SessionStatus status)
        => status == SessionStatus.Valid || status == SessionStatus.Uploaded;

    /// <summary>是否进入本地排行榜：有效、已上传或本地成绩。</summary>
    public static bool IsLocallyRanked(SessionStatus status)
        => IsGloballyRanked(status) || status == SessionStatus.Local;

    /// <summary>是否允许上传服务器：无效 session 不上传（需求 7.2.3）。</summary>
    public static bool CanUpload(SessionStatus status)
        => status != SessionStatus.Invalid;
}

/// <summary>九宫格固定靶刷新位置选择（需求 5.1）。</summary>
public static class FixedTargetSelector
{
    public const int GridSize = 9;

    /// <summary>
    /// 从九宫中选择下一个目标位置：排除上一枪命中位置与当前被占用位置。
    /// </summary>
    /// <param name="lastHitIndex">上一枪命中位置（无则为 null）。</param>
    /// <param name="occupiedIndex">当前被占用位置（无则为 null）。</param>
    /// <param name="random">随机源。</param>
    public static int Select(int? lastHitIndex, int? occupiedIndex, Random random)
    {
        var excluded = new HashSet<int>();
        if (lastHitIndex is >= 0 and < GridSize)
        {
            excluded.Add(lastHitIndex.Value);
        }

        if (occupiedIndex is >= 0 and < GridSize)
        {
            excluded.Add(occupiedIndex.Value);
        }

        var candidates = Enumerable.Range(0, GridSize).Where(i => !excluded.Contains(i)).ToList();

        // 理论上排除两个位置后至少剩余 7 个；极端兜底：退回全量九宫格。
        if (candidates.Count == 0)
        {
            candidates = Enumerable.Range(0, GridSize).ToList();
        }

        return candidates[random.Next(candidates.Count)];
    }
}
