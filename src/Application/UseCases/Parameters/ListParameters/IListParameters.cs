using InventoryManager.Application.Mapping;

namespace InventoryManager.Application.UseCases.Parameters.ListParameters;

public interface IListParameters
{
    Task<IEnumerable<ParameterOutput>> ExecuteAsync(CancellationToken ct);
}
