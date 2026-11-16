using EsportsTrainingAnalysis.Contracts;
using EsportsTrainingAnalysis.Domain.Models;
using EsportsTrainingAnalysis.Domain.Rules;
using EsportsTrainingAnalysis.Domain.Users;

namespace EsportsTrainingAnalysis.Domain.Repositories;

/// <summary>用户账户仓储。</summary>
public interface IUserRepository
{
    Task<UserAccount?> FindByNameAsync(string username, CancellationToken cancellationToken);

    Task<UserAccount?> FindByIdAsync(string userId, CancellationToken cancellationToken);

    Task AddAsync(UserAccount user, CancellationToken cancellationToken);
}

/// <summary>训练 session 仓储。</summary>
public interface ISessionRepository
{
    Task AddAsync(TrainingSession session, CancellationToken cancellationToken);

    Task<TrainingSession?> GetByIdAsync(string sessionId, string userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<TrainingSession>> QueryByUserAsync(
        string userId,
        DateTimeOffset? from,
        DateTimeOffset? to,
        CancellationToken cancellationToken);

    Task UpdateAsync(TrainingSession session, CancellationToken cancellationToken);
}

/// <summary>标准模式配置仓储（需求 8.1）。</summary>
public interface IStandardConfigRepository
{
    Task<IReadOnlyList<StandardConfigDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<StandardConfigDto?> GetByModeVersionAsync(TrainingMode mode, string version, CancellationToken cancellationToken);
}

/// <summary>排行榜仓储。</summary>
public interface ILeaderboardRepository
{
    Task<IReadOnlyList<LeaderboardCandidate>> GetGlobalEntriesAsync(
        TrainingMode mode,
        LeaderboardMetric metric,
        CancellationToken cancellationToken);

    Task RecordGlobalEntryAsync(TrainingSession session, CancellationToken cancellationToken);
}
