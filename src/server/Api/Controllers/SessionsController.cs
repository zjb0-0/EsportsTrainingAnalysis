using EsportsTrainingAnalysis.Application.Sessions;
using EsportsTrainingAnalysis.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace EsportsTrainingAnalysis.Api.Controllers;

/// <summary>训练 session 接口。</summary>
[ApiController]
[Route("api/sessions")]
public sealed class SessionsController : ControllerBase
{
    private readonly SubmitSessionHandler _submitHandler;
    private readonly GetHistoryHandler _historyHandler;
    private readonly UploadLocalSessionHandler _uploadHandler;

    public SessionsController(
        SubmitSessionHandler submitHandler,
        GetHistoryHandler historyHandler,
        UploadLocalSessionHandler uploadHandler)
    {
        _submitHandler = submitHandler;
        _historyHandler = historyHandler;
        _uploadHandler = uploadHandler;
    }

    /// <summary>提交一次训练 session。</summary>
    [HttpPost]
    public async Task<ActionResult<SessionSummaryDto>> Submit(
        [FromBody] SessionSubmissionDto submission,
        CancellationToken cancellationToken)
    {
        string userId = CurrentUser();
        var result = await _submitHandler.HandleAsync(userId, submission, cancellationToken);
        return Ok(result);
    }

    /// <summary>按日期范围查询个人历史记录。</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SessionSummaryDto>>> History(
        [FromQuery] DateTimeOffset? from,
        [FromQuery] DateTimeOffset? to,
        CancellationToken cancellationToken)
    {
        string userId = CurrentUser();
        var result = await _historyHandler.HandleAsync(userId, from, to, cancellationToken);
        return Ok(result);
    }

    /// <summary>手动上传本地成绩。</summary>
    [HttpPost("{sessionId}/upload")]
    public async Task<ActionResult<SessionSummaryDto>> Upload(
        string sessionId,
        CancellationToken cancellationToken)
    {
        string userId = CurrentUser();
        var result = await _uploadHandler.HandleAsync(userId, sessionId, cancellationToken);
        return Ok(result);
    }

    // 认证流程落地后，userId 应从已校验的凭证声明中解析；当前骨架从请求头读取占位。
    private string CurrentUser() =>
        Request.Headers.TryGetValue("X-User-Id", out var values) && !string.IsNullOrEmpty(values.FirstOrDefault())
            ? values.First()!
            : "anonymous";
}
