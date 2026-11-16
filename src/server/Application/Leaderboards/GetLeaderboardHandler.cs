using EsportsTrainingAnalysis.Contracts;
using EsportsTrainingAnalysis.Domain.Repositories;
using EsportsTrainingAnalysis.Domain.Rules;

namespace EsportsTrainingAnalysis.Application.Leaderboards;

/// <summary>查询分项排行榜（需求 8.2、8.4）。</summary>
public sealed class GetLeaderboardHandler
{
    private readonly ILeaderboardRepository _leaderboards;

    public GetLeaderboardHandler(ILeaderboardRepository leaderboards)
    {
        _leaderboards = leaderboards;
    }

    public async Task<IReadOnlyList<LeaderboardEntryDto>> HandleAsync(
        TrainingMode mode,
        LeaderboardMetric metric,
        CancellationToken cancellationToken)
    {
        var direction = GetDirection(metric);
        var candidates = await _leaderboards.GetGlobalEntriesAsync(mode, metric, cancellationToken);
        var ranked = LeaderboardRules.Rank(candidates, direction);

        return ranked
            .Select(e => new LeaderboardEntryDto
            {
                Rank = e.Rank,
                UserId = e.UserId,
                Username = e.Username,
                MetricValue = e.MetricValue,
                SessionId = e.SessionId,
                StandardConfigVersion = e.StandardConfigVersion
            })
            .ToList();
    }

    private static SortDirection GetDirection(LeaderboardMetric metric)
    {
        // 训练用时、平均反应耗时越低越靠前；其余指标越高越靠前（需求 8.4）。
        return metric is LeaderboardMetric.TrainingTime or LeaderboardMetric.AverageReactionMs
            ? SortDirection.Ascending
            : SortDirection.Descending;
    }
}
