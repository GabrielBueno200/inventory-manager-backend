
using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Domain.Interfaces;

namespace InventoryManager.Application.UseCases.Parameters.ListParameters;

public sealed class ListParameters(IStockParameterRepository repository) : IListParameters
{
    public async Task<IEnumerable<ParameterOutput>> ExecuteAsync(CancellationToken ct)
    {
        var parameters = await repository.GetAllAsync(ct);
        return parameters.Select(StockParameterMapper.ToOutput);
    }
}
