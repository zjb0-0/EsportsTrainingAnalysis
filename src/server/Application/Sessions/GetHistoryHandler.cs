using EsportsTrainingAnalysis.Application.Mapping;
using EsportsTrainingAnalysis.Contracts;
using EsportsTrainingAnalysis.Domain.Repositories;

namespace EsportsTrainingAnalysis.Application.Sessions;

/// <summary>查询个人历史记录（需求 7.1）。</summary>
public sealed class GetHistoryHandler
{
    private readonly ISessionRepository _sessions;

    public GetHistoryHandler(ISessionRepository sessions)
    {
        _sessions = sessions;
    }

    public async Task<IReadOnlyList<SessionSummaryDto>> HandleAsync(
        string userId,
        DateTimeOffset? from,
        DateTimeOffset? to,
        CancellationToken cancellationToken)
    {
        var sessions = await _sessions.QueryByUserAsync(userId, from, to, cancellationToken);
        return sessions.Select(SessionMapper.ToSummary).ToList();
    }
}
