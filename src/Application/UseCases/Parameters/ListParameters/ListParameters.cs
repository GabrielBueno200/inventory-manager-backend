namespace InventoryManager.Application.UseCases.Parameters.ListParameters;

using InventoryManager.Application.Mapping;
using InventoryManager.Domain.Interfaces;

public sealed class ListParameters(IStockParameterRepository repository) : IListParameters
{
    public async Task<IEnumerable<ParameterOutput>> ExecuteAsync(CancellationToken ct)
    {
        var parameters = await repository.GetAllAsync(ct);
        return parameters.Select(StockParameterMapper.ToOutput);
    }
}
