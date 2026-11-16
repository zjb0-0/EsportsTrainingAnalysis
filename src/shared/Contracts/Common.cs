namespace EsportsTrainingAnalysis.Contracts;

/// <summary>跨端协议常量。契约版本随不兼容变更递增。</summary>
public static class ProtocolInfo
{
    /// <summary>当前通信契约版本。</summary>
    public const string ContractVersion = "1.0.0";

    /// <summary>认证请求头名称。</summary>
    public const string AuthorizationHeader = "Authorization";

    /// <summary>Bearer 方案前缀。</summary>
    public const string BearerPrefix = "Bearer ";
}

/// <summary>服务端返回的业务错误码。</summary>
public enum ErrorCode
{
    /// <summary>未分类错误。</summary>
    Unknown = 0,

    /// <summary>请求参数校验失败。</summary>
    ValidationFailed = 1,

    /// <summary>未认证或凭证无效。</summary>
    Unauthorized = 2,

    /// <summary>已认证但无权访问该资源。</summary>
    Forbidden = 3,

    /// <summary>资源不存在。</summary>
    NotFound = 4,

    /// <summary>请求的 session 状态不允许该操作。</summary>
    InvalidSessionState = 5,

    /// <summary>标准配置版本不存在或已过期。</summary>
    UnknownStandardVersion = 6
}

/// <summary>统一错误响应体。</summary>
public sealed class ApiError
{
    /// <summary>业务错误码。</summary>
    public ErrorCode Code { get; init; }

    /// <summary>面向调用方的可读说明（不暴露内部敏感信息）。</summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>字段级校验细节，键为字段名。</summary>
    public IReadOnlyDictionary<string, string[]>? Details { get; init; }
}
