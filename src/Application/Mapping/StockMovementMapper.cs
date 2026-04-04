using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Domain.Entities;
using InventoryManager.Domain.Enums;

namespace InventoryManager.Application.Mapping;

public static class StockMovementMapper
{
    extension(StockMovement movement)
    {
        public MovementOutput ToOutput() =>
            new(
                movement.Id,
                movement.ProductId,
                movement.AccountId,
                movement.Type == MovementType.Entry ? "entry" : "exit",
                movement.Quantity,
                movement.Notes,
                movement.CreatedAt,
                movement.PreviousBalance,
                movement.ResultingBalance);
    }
}
