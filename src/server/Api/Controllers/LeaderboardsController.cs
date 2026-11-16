using EsportsTrainingAnalysis.Application.Leaderboards;
using EsportsTrainingAnalysis.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace EsportsTrainingAnalysis.Api.Controllers;

/// <summary>分项排行榜接口。</summary>
[ApiController]
[Route("api/leaderboards")]
public sealed class LeaderboardsController : ControllerBase
{
    private readonly GetLeaderboardHandler _handler;

    public LeaderboardsController(GetLeaderboardHandler handler)
    {
        _handler = handler;
    }

    /// <summary>按训练项目与指标查询排行榜。</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<LeaderboardEntryDto>>> Get(
        [FromQuery] TrainingMode mode,
        [FromQuery] LeaderboardMetric metric,
        CancellationToken cancellationToken)
    {
        var result = await _handler.HandleAsync(mode, metric, cancellationToken);
        return Ok(result);
    }
}
