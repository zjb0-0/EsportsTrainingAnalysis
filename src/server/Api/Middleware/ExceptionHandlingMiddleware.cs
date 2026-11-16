using EsportsTrainingAnalysis.Application.Common;
using EsportsTrainingAnalysis.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace EsportsTrainingAnalysis.Api.Middleware;

/// <summary>将应用层异常转换为统一错误响应（需求：不暴露内部敏感信息）。</summary>
public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new ApiError
            {
                Code = ErrorCode.ValidationFailed,
                Message = ex.Message,
                Details = ex.Errors
            });
        }
        catch (NotFoundException ex)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsJsonAsync(new ApiError
            {
                Code = ErrorCode.NotFound,
                Message = ex.Message
            });
        }
        catch (InvalidSessionStateException ex)
        {
            context.Response.StatusCode = StatusCodes.Status409Conflict;
            await context.Response.WriteAsJsonAsync(new ApiError
            {
                Code = ErrorCode.InvalidSessionState,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "未处理的服务端异常。");
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new ApiError
            {
                Code = ErrorCode.Unknown,
                Message = "服务器内部错误。"
            });
        }
    }
}
