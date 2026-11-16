using EsportsTrainingAnalysis.Application.Standards;
using EsportsTrainingAnalysis.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace EsportsTrainingAnalysis.Api.Controllers;

/// <summary>标准模式配置接口。</summary>
[ApiController]
[Route("api/standards")]
public sealed class StandardsController : ControllerBase
{
    private readonly GetStandardConfigsHandler _handler;

    public StandardsController(GetStandardConfigsHandler handler)
    {
        _handler = handler;
    }

    /// <summary>获取三种训练项目的标准模式参数与版本。</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StandardConfigDto>>> Get(CancellationToken cancellationToken)
    {
        var result = await _handler.HandleAsync(cancellationToken);
        return Ok(result);
    }
}
