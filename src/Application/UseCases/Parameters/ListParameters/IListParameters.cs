using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;

namespace InventoryManager.Application.UseCases.Parameters.ListParameters;

public interface IListParameters
{
    Task<IEnumerable<ParameterOutput>> ExecuteAsync(CancellationToken ct);
}
