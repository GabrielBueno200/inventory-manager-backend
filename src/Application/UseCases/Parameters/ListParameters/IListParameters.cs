namespace InventoryManager.Application.UseCases.Parameters.ListParameters;

using InventoryManager.Application.Mapping;

public interface IListParameters
{
    Task<IEnumerable<ParameterOutput>> ExecuteAsync(CancellationToken ct);
}
