using System.Collections.Concurrent;
using EsportsTrainingAnalysis.Contracts;
using EsportsTrainingAnalysis.Domain.Models;
using EsportsTrainingAnalysis.Domain.Repositories;
using EsportsTrainingAnalysis.Domain.Rules;
using EsportsTrainingAnalysis.Domain.Users;

namespace EsportsTrainingAnalysis.Infrastructure.Persistence;

/// <summary>
/// 内存仓储实现，用于本地开发与单元测试。
/// 生产环境应替换为 PostgreSQL + EF Core 实现；接口保持不变（架构文档 依赖边界）。
/// </summary>
public sealed class InMemoryUserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<string, UserAccount> _users = new();
    private readonly ConcurrentDictionary<string, string> _nameIndex = new();

    public Task<UserAccount?> FindByNameAsync(string username, CancellationToken cancellationToken)
    {
        _nameIndex.TryGetValue(username, out var id);
        return Task.FromResult(id is null ? null : _users.GetValueOrDefault(id));
    }

    public Task<UserAccount?> FindByIdAsync(string userId, CancellationToken cancellationToken)
        => Task.FromResult(_users.GetValueOrDefault(userId));

    public Task AddAsync(UserAccount user, CancellationToken cancellationToken)
    {
        _users[user.UserId] = user;
        _nameIndex[user.Username] = user.UserId;
        return Task.CompletedTask;
    }
}

/// <summary>内存 session 仓储。</summary>
public sealed class InMemorySessionRepository : ISessionRepository
{
    private readonly ConcurrentDictionary<string, TrainingSession> _sessions = new();

    public Task AddAsync(TrainingSession session, CancellationToken cancellationToken)
    {
        _sessions[session.SessionId] = session;
        return Task.CompletedTask;
    }

    public Task<TrainingSession?> GetByIdAsync(string sessionId, string userId, CancellationToken cancellationToken)
    {
        if (_sessions.TryGetValue(sessionId, out var session) && session.UserId == userId)
        {
            return Task.FromResult<TrainingSession?>(session);
        }

        return Task.FromResult<TrainingSession?>(null);
    }

    public Task<IReadOnlyList<TrainingSession>> QueryByUserAsync(
        string userId,
        DateTimeOffset? from,
        DateTimeOffset? to,
        CancellationToken cancellationToken)
    {
        IEnumerable<TrainingSession> query = _sessions.Values.Where(s => s.UserId == userId);

        if (from.HasValue)
        {
            long fromMs = from.Value.ToUnixTimeMilliseconds();
            query = query.Where(s => s.StartedMs >= fromMs);
        }

        if (to.HasValue)
        {
            long toMs = to.Value.ToUnixTimeMilliseconds();
            query = query.Where(s => s.StartedMs <= toMs);
        }

        return Task.FromResult<IReadOnlyList<TrainingSession>>(
            query.OrderByDescending(s => s.StartedMs).ToList());
    }

    public Task UpdateAsync(TrainingSession session, CancellationToken cancellationToken)
    {
        _sessions[session.SessionId] = session;
        return Task.CompletedTask;
    }
}

/// <summary>内存标准配置仓储，内置种子标准配置（需求 8.1）。</summary>
public sealed class InMemoryStandardConfigRepository : IStandardConfigRepository
{
    private readonly IReadOnlyList<StandardConfigDto> _standards;

    public InMemoryStandardConfigRepository()
    {
        const string version = "std-1.0.0";
        _standards = new[]
        {
            new StandardConfigDto
            {
                Mode = TrainingMode.FixedTarget,
                Version = version,
                Config = new TrainingConfigDto
                {
                    Mode = TrainingMode.FixedTarget,
                    EndMode = EndMode.Countdown,
                    CountdownSeconds = 60,
                    TargetSizeRatio = 0.08,
                    AreaX = 0.1, AreaY = 0.15, AreaWidth = 0.8, AreaHeight = 0.7,
                    IsStandardMode = true,
                    StandardConfigVersion = version
                }
            },
            new StandardConfigDto
            {
                Mode = TrainingMode.MovingTarget,
                Version = version,
                Config = new TrainingConfigDto
                {
                    Mode = TrainingMode.MovingTarget,
                    EndMode = EndMode.Countdown,
                    CountdownSeconds = 60,
                    TargetSizeRatio = 0.08,
                    AreaX = 0.1, AreaY = 0.15, AreaWidth = 0.8, AreaHeight = 0.7,
                    TargetSpeedPxPerSec = 120,
                    SampleFrequencyHz = 10,
                    Trajectory = TrajectoryType.RandomPolyline,
                    IsStandardMode = true,
                    StandardConfigVersion = version
                }
            },
            new StandardConfigDto
            {
                Mode = TrainingMode.ReactionTarget,
                Version = version,
                Config = new TrainingConfigDto
                {
                    Mode = TrainingMode.ReactionTarget,
                    EndMode = EndMode.Countdown,
                    CountdownSeconds = 60,
                    TargetSizeRatio = 0.08,
                    AreaX = 0.1, AreaY = 0.15, AreaWidth = 0.8, AreaHeight = 0.7,
                    ReactionHideMs = 0,
                    IsStandardMode = true,
                    StandardConfigVersion = version
                }
            }
        };
    }

    public Task<IReadOnlyList<StandardConfigDto>> GetAllAsync(CancellationToken cancellationToken)
        => Task.FromResult(_standards);

    public Task<StandardConfigDto?> GetByModeVersionAsync(TrainingMode mode, string version, CancellationToken cancellationToken)
        => Task.FromResult(_standards.FirstOrDefault(s => s.Mode == mode && s.Version == version));
}

/// <summary>内存排行榜仓储：仅记录具备全局资格的成绩。</summary>
public sealed class InMemoryLeaderboardRepository : ILeaderboardRepository
{
    private readonly ConcurrentDictionary<string, TrainingSession> _entries = new();

    public Task<IReadOnlyList<LeaderboardCandidate>> GetGlobalEntriesAsync(
        TrainingMode mode,
        LeaderboardMetric metric,
        CancellationToken cancellationToken)
    {
        var candidates = _entries.Values
            .Where(s => s.Config.Mode == mode)
            .Select(s => new LeaderboardCandidate(
                s.UserId,
                s.UserId,
                MetricValue(s, metric),
                s.SessionId,
                s.Config.StandardConfigVersion ?? string.Empty))
            .ToList();

        return Task.FromResult<IReadOnlyList<LeaderboardCandidate>>(candidates);
    }

    public Task RecordGlobalEntryAsync(TrainingSession session, CancellationToken cancellationToken)
    {
        _entries[session.SessionId] = session;
        return Task.CompletedTask;
    }

    private static double MetricValue(TrainingSession session, LeaderboardMetric metric) => metric switch
    {
        LeaderboardMetric.TargetCount => session.HitCount ?? session.ClickMetrics?.ValidClicks ?? 0,
        LeaderboardMetric.TrainingTime => session.EffectiveTrainingSeconds,
        LeaderboardMetric.TotalClickFrequency => session.ClickMetrics?.TotalClickFrequency ?? 0,
        LeaderboardMetric.ValidClickFrequency => session.ClickMetrics?.ValidClickFrequency ?? 0,
        LeaderboardMetric.ValidClickRate => session.ClickMetrics?.ValidClickRate ?? 0,
        LeaderboardMetric.AverageReactionMs => session.AverageReactionMs ?? 0,
        LeaderboardMetric.CrosshairCoverage => session.CrosshairCoverage ?? 0,
        _ => 0
    };
}
