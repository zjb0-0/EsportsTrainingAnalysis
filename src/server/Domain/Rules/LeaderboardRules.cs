using EsportsTrainingAnalysis.Contracts;

namespace EsportsTrainingAnalysis.Domain.Rules;

/// <summary>排行榜候选条目（领域层）。</summary>
public sealed record LeaderboardCandidate(
    string UserId,
    string Username,
    double MetricValue,
    string SessionId,
    string StandardConfigVersion);

/// <summary>带名次的排行条目。</summary>
public sealed record RankedEntry(
    int Rank,
    string UserId,
    string Username,
    double MetricValue,
    string SessionId,
    string StandardConfigVersion);

/// <summary>排行榜排序与并列名次规则（需求 8.4、决策 7）。</summary>
public static class LeaderboardRules
{
    /// <summary>
    /// 按指标方向排序并分配竞赛名次：并列同名次，其后名次顺延。
    /// </summary>
    public static IReadOnlyList<RankedEntry> Rank(
        IEnumerable<LeaderboardCandidate> candidates,
        SortDirection direction)
    {
        var list = candidates.ToList();

        IEnumerable<LeaderboardCandidate> ordered = direction == SortDirection.Ascending
            ? list.OrderBy(c => c.MetricValue)
            : list.OrderByDescending(c => c.MetricValue);

        var ranked = new List<RankedEntry>();
        int lastRank = 0;
        double? lastValue = null;

        foreach (var (index, candidate) in ordered.Select((c, i) => (i, c)))
        {
            int rank;
            if (lastValue.HasValue && Math.Abs(candidate.MetricValue - lastValue.Value) < 1e-9)
            {
                rank = lastRank;
            }
            else
            {
                rank = index + 1;
                lastRank = rank;
                lastValue = candidate.MetricValue;
            }

            ranked.Add(new RankedEntry(
                rank,
                candidate.UserId,
                candidate.Username,
                candidate.MetricValue,
                candidate.SessionId,
                candidate.StandardConfigVersion));
        }

        return ranked;
    }
}
