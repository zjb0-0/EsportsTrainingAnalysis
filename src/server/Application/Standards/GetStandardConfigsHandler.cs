using EsportsTrainingAnalysis.Contracts;
using EsportsTrainingAnalysis.Domain.Repositories;

namespace EsportsTrainingAnalysis.Application.Standards;

/// <summary>获取服务器下发的标准模式配置（需求 8.1）。</summary>
public sealed class GetStandardConfigsHandler
{
    private readonly IStandardConfigRepository _standards;

    public GetStandardConfigsHandler(IStandardConfigRepository standards)
    {
        _standards = standards;
    }

    public Task<IReadOnlyList<StandardConfigDto>> HandleAsync(CancellationToken cancellationToken)
        => _standards.GetAllAsync(cancellationToken);
}
