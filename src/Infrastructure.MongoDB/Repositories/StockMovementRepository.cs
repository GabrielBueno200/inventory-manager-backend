using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Domain.Entities;
using InventoryManager.Domain.Enums;
using InventoryManager.Domain.Interfaces;
using MongoDB.Driver;

namespace InventoryManager.Infrastructure.Repositories;

public sealed class StockMovementRepository(IMongoDatabase database) : IStockMovementRepository
{
    private readonly IMongoCollection<StockMovement> _collection = database.GetCollection<StockMovement>("movements");

    public async Task<PagedOutput<StockMovement>> GetByProductIdAsync(
        string productId,
        DateTime? from,
        DateTime? to,
        MovementType? type,
        string? accountId,
        string sortBy,
        string sortOrder,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var builder = Builders<StockMovement>.Filter;
        var filter = builder.Eq(m => m.ProductId, productId);

        if (from.HasValue)
        {
            filter &= builder.Gte(m => m.CreatedAt, from.Value.Date);
        }

        if (to.HasValue)
        {
            filter &= builder.Lte(m => m.CreatedAt, to.Value.Date.AddDays(1).AddTicks(-1));
        }

        if (type.HasValue)
        {
            filter &= builder.Eq(m => m.Type, type.Value);
        }

        if (!string.IsNullOrEmpty(accountId))
        {
            filter &= builder.Eq(m => m.AccountId, accountId);
        }

        var total = (int)await _collection.CountDocumentsAsync(filter, cancellationToken: ct);
        var totalPages = (int)Math.Ceiling((double)total / pageSize);

        var sortDefinition = BuildSort(sortBy, sortOrder);

        var data = await _collection
            .Find(filter)
            .Sort(sortDefinition)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(ct);

        return new PagedOutput<StockMovement>(data, page, pageSize, total, totalPages);
    }

    public async Task<StockMovement> AddAsync(StockMovement movement, CancellationToken ct)
    {
        await _collection.InsertOneAsync(movement, cancellationToken: ct);
        return movement;
    }

    private static SortDefinition<StockMovement> BuildSort(string sortBy, string sortOrder)
    {
        var sortBuilder = Builders<StockMovement>.Sort;
        var isAscending = sortOrder.Equals("asc", StringComparison.OrdinalIgnoreCase);

        return sortBy.ToUpperInvariant() switch
        {
            "TYPE" => isAscending ? sortBuilder.Ascending(m => m.Type) : sortBuilder.Descending(m => m.Type),
            "QUANTITY" => isAscending ? sortBuilder.Ascending(m => m.Quantity) : sortBuilder.Descending(m => m.Quantity),
            _ => isAscending ? sortBuilder.Ascending(m => m.CreatedAt) : sortBuilder.Descending(m => m.CreatedAt),
        };
    }
}
