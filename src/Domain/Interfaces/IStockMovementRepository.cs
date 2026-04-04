namespace InventoryManager.Domain.Interfaces;

using InventoryManager.Domain.Entities;
using InventoryManager.Domain.Enums;

public interface IStockMovementRepository
{
    Task<(IEnumerable<StockMovement> Items, int Total)> GetByProductIdAsync(
        string productId,
        DateTime? from,
        DateTime? to,
        MovementType? type,
        string? accountId,
        string sortBy,
        string sortOrder,
        int page,
        int pageSize,
        CancellationToken ct);

    Task<StockMovement> AddAsync(StockMovement movement, CancellationToken ct);
}
