using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Domain.Entities;
using InventoryManager.Domain.Enums;

namespace InventoryManager.Domain.Interfaces;

public interface IStockMovementRepository
{
    Task<PagedOutput<StockMovement>> GetByProductIdAsync(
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
