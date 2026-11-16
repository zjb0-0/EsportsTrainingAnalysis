using EsportsTrainingAnalysis.Application.Common;
using EsportsTrainingAnalysis.Application.Mapping;
using EsportsTrainingAnalysis.Application.Validation;
using EsportsTrainingAnalysis.Contracts;
using EsportsTrainingAnalysis.Domain.Repositories;
using EsportsTrainingAnalysis.Domain.Rules;

namespace EsportsTrainingAnalysis.Application.Sessions;

/// <summary>提交一次训练 session 的用例。</summary>
public sealed class SubmitSessionHandler
{
    private readonly ISessionRepository _sessions;
    private readonly ILeaderboardRepository _leaderboards;

    public SubmitSessionHandler(ISessionRepository sessions, ILeaderboardRepository leaderboards)
    {
        _sessions = sessions;
        _leaderboards = leaderboards;
    }

    public async Task<SessionSummaryDto> HandleAsync(
        string userId,
        SessionSubmissionDto submission,
        CancellationToken cancellationToken)
    {
        var validationErrors = TrainingConfigValidator.Validate(submission.Config);
        if (validationErrors.Count > 0)
        {
            throw new ValidationException(validationErrors);
        }

        string sessionId = Guid.NewGuid().ToString("N");
        var session = SessionMapper.ToDomain(userId, sessionId, submission);

        await _sessions.AddAsync(session, cancellationToken);

        // 仅具备全局排行资格的成绩写入全局榜；本地成绩与无效成绩不进入（需求 8.3）。
        if (SessionRules.IsGloballyRanked(session.Status))
        {
            await _leaderboards.RecordGlobalEntryAsync(session, cancellationToken);
        }

        return SessionMapper.ToSummary(session);
    }
}
