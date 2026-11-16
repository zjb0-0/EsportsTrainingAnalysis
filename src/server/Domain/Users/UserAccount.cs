namespace EsportsTrainingAnalysis.Domain.Users;

/// <summary>用户账户领域实体。密码哈希由基础设施层处理，不在实体中保存明文。</summary>
public sealed class UserAccount
{
    public string UserId { get; }

    public string Username { get; }

    /// <summary>密码哈希（由认证基础设施生成与校验）。</summary>
    public string PasswordHash { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public UserAccount(string userId, string username, string passwordHash, DateTimeOffset createdAt)
    {
        UserId = userId;
        Username = username;
        PasswordHash = passwordHash;
        CreatedAt = createdAt;
    }

    public void UpdatePasswordHash(string passwordHash)
    {
        PasswordHash = passwordHash;
    }
}
