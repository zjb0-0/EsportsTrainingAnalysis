using EsportsTrainingAnalysis.Application.Common;
using EsportsTrainingAnalysis.Application.Mapping;
using EsportsTrainingAnalysis.Contracts;
using EsportsTrainingAnalysis.Domain.Repositories;
using EsportsTrainingAnalysis.Domain.Rules;

namespace EsportsTrainingAnalysis.Application.Sessions;

/// <summary>手动上传本地成绩（需求 7.3）。</summary>
public sealed class UploadLocalSessionHandler
{
    private readonly ISessionRepository _sessions;
    private readonly ILeaderboardRepository _leaderboards;

    public UploadLocalSessionHandler(ISessionRepository sessions, ILeaderboardRepository leaderboards)
    {
        _sessions = sessions;
        _leaderboards = leaderboards;
    }

    public async Task<SessionSummaryDto> HandleAsync(
        string userId,
        string sessionId,
        CancellationToken cancellationToken)
    {
        var session = await _sessions.GetByIdAsync(sessionId, userId, cancellationToken)
            ?? throw new NotFoundException("未找到该训练记录。");

        if (!SessionRules.CanUpload(session.Status))
        {
            throw new InvalidSessionStateException("无效 session 不允许上传服务器。");
        }

        session.MarkUploaded();
        await _sessions.UpdateAsync(session, cancellationToken);

        if (SessionRules.IsGloballyRanked(session.Status))
        {
            await _leaderboards.RecordGlobalEntryAsync(session, cancellationToken);
        }

        return SessionMapper.ToSummary(session);
    }
}
