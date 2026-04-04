using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Domain.Entities;
using InventoryManager.Domain.Enums;
using InventoryManager.Domain.Interfaces;

namespace InventoryManager.UnitTests.Fakes;

public sealed class FakeStockMovementRepository : IStockMovementRepository
{
    private readonly List<StockMovement> _store = [];

    public Task<PagedOutput<StockMovement>> GetByProductIdAsync(
        string productId,
        DateTime? from, DateTime? to,
        MovementType? type,
        string? accountId,
        string sortBy, string sortOrder,
        int page, int pageSize,
        CancellationToken ct)
    {
        var items = _store.Where(m => m.ProductId == productId);

        if (from.HasValue)
        {
            items = items.Where(m => m.CreatedAt >= from.Value);
        }

        if (to.HasValue)
        {
            items = items.Where(m => m.CreatedAt <= to.Value);
        }

        if (type.HasValue)
        {
            items = items.Where(m => m.Type == type.Value);
        }

        if (!string.IsNullOrEmpty(accountId))
        {
            items = items.Where(m => m.AccountId == accountId);
        }

        var list = items.ToList();
        var total = list.Count;
        var totalPages = pageSize > 0 ? (int)Math.Ceiling((double)total / pageSize) : 0;
        var data = list.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return Task.FromResult(new PagedOutput<StockMovement>(data, page, pageSize, total, totalPages));
    }

    public Task<StockMovement> AddAsync(StockMovement movement, CancellationToken ct)
    {
        var id = Guid.NewGuid().ToString();
        typeof(StockMovement).GetProperty("Id")!.SetValue(movement, id);
        _store.Add(movement);
        return Task.FromResult(movement);
    }
}
