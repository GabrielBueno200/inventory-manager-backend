using InventoryManager.Domain.Entities;
using MongoDB.Driver;

namespace InventoryManager.Infrastructure.Seed;

public static class StockParameterSeed
{
    public static async Task EnsureAsync(IMongoDatabase database, CancellationToken ct = default)
    {
        var collection = database.GetCollection<StockParameter>("parameters");

        var defaults = new[]
        {
            new StockParameter("param-normal", "Estoque Normal", 20, "#16a34a"),
            new StockParameter("param-medium", "Estoque Médio",  10, "#d97706"),
            new StockParameter("param-low",    "Estoque Baixo",   0, "#dc2626"),
        };

        foreach (var param in defaults)
        {
            var exists = await collection.Find(p => p.Id == param.Id).AnyAsync(ct);
            if (!exists)
            {
                await collection.InsertOneAsync(param, cancellationToken: ct);
            }
        }
    }
}
