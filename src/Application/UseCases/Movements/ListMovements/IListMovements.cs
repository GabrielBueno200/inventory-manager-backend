namespace InventoryManager.Application.UseCases.Movements.ListMovements;

using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Application.Mapping;

public interface IListMovements
{
    Task<PagedOutput<MovementOutput>> ExecuteAsync(ListMovementsInput input, CancellationToken ct);
}
