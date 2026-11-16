namespace EsportsTrainingAnalysis.Application.Common;

/// <summary>应用层业务异常基类。</summary>
public abstract class ApplicationException : Exception
{
    protected ApplicationException(string message) : base(message)
    {
    }
}

/// <summary>请求参数校验失败。</summary>
public sealed class ValidationException : ApplicationException
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("请求参数校验失败。")
    {
        Errors = errors;
    }
}

/// <summary>资源不存在。</summary>
public sealed class NotFoundException : ApplicationException
{
    public NotFoundException(string message) : base(message)
    {
    }
}

/// <summary>当前 session 状态不允许该操作。</summary>
public sealed class InvalidSessionStateException : ApplicationException
{
    public InvalidSessionStateException(string message) : base(message)
    {
    }
}
