
using InventoryManager.Domain.Entities;
using InventoryManager.Domain.Enums;

namespace InventoryManager.Application.Mapping;

public record MovementOutput(
    string Id,
    string ProductId,
    string AccountId,
    string Type,
    int Quantity,
    string? Notes,
    DateTime CreatedAt,
    int PreviousBalance,
    int ResultingBalance);

public static class StockMovementMapper
{
    public static MovementOutput ToOutput(StockMovement movement) =>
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
