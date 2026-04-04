using InventoryManager.Domain.Entities;
using InventoryManager.Domain.Interfaces;
using MongoDB.Driver;

namespace InventoryManager.Infrastructure.Repositories;

public sealed class StockParameterRepository(IMongoDatabase database) : IStockParameterRepository
{
    private readonly IMongoCollection<StockParameter> _collection = database.GetCollection<StockParameter>("parameters");

    public async Task<IEnumerable<StockParameter>> GetAllAsync(CancellationToken ct)
    {
        return await _collection.Find(FilterDefinition<StockParameter>.Empty).ToListAsync(ct);
    }

    public async Task<StockParameter?> GetByIdAsync(string id, CancellationToken ct)
    {
        return await _collection.Find(p => p.Id == id).FirstOrDefaultAsync(ct);
    }

    public async Task<StockParameter> UpdateAsync(StockParameter parameter, CancellationToken ct)
    {
        await _collection.ReplaceOneAsync(p => p.Id == parameter.Id, parameter, cancellationToken: ct);
        return parameter;
    }
}
