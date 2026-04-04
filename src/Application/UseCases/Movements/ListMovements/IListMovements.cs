using InventoryManager.CrossCutting.Outputs;

namespace InventoryManager.Application.UseCases.Movements.ListMovements;

public interface IListMovements
{
    Task<PagedOutput<MovementOutput>> ExecuteAsync(ListMovementsInput input, CancellationToken ct);
}
