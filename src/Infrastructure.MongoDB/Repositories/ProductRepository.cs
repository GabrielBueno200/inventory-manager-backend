using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Domain.Entities;
using InventoryManager.Domain.Interfaces;
using MongoDB.Driver;

namespace InventoryManager.Infrastructure.Repositories;

public sealed class ProductRepository(IMongoDatabase database) : IProductRepository
{
    private readonly IMongoCollection<Product> _collection = database.GetCollection<Product>("products");

    public async Task<PagedOutput<Product>> GetAllAsync(
        string? search,
        string? state,
        int? normalThreshold,
        int? mediumThreshold,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var builder = Builders<Product>.Filter;
        var filter = builder.Empty;

        if (!string.IsNullOrWhiteSpace(search))
        {
            filter &= builder.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(search, "i"));
        }

        if (!string.IsNullOrEmpty(state) && state != "all")
        {
            filter &= state switch
            {
                "normal" => builder.Gte(p => p.Quantity, normalThreshold ?? 20),
                "medium" => builder.And(
                    builder.Gte(p => p.Quantity, mediumThreshold ?? 10),
                    builder.Lt(p => p.Quantity, normalThreshold ?? 20)),
                "low" => builder.And(
                    builder.Gte(p => p.Quantity, 0),
                    builder.Lt(p => p.Quantity, mediumThreshold ?? 10)),
                "negative" => builder.Lt(p => p.Quantity, 0),
                _ => builder.Empty,
            };
        }

        var total = (int)await _collection.CountDocumentsAsync(filter, cancellationToken: ct);
        var totalPages = (int)Math.Ceiling((double)total / pageSize);

        var data = await _collection
            .Find(filter)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(ct);

        return new PagedOutput<Product>(data, page, pageSize, total, totalPages);
    }

    public async Task<Product?> GetByIdAsync(string id, CancellationToken ct)
    {
        return await _collection.Find(p => p.Id == id).FirstOrDefaultAsync(ct);
    }

    public async Task<Product> AddAsync(Product product, CancellationToken ct)
    {
        await _collection.InsertOneAsync(product, cancellationToken: ct);
        return product;
    }

    public async Task<Product> UpdateAsync(Product product, CancellationToken ct)
    {
        await _collection.ReplaceOneAsync(p => p.Id == product.Id, product, cancellationToken: ct);
        return product;
    }

    public async Task DeleteAsync(string id, CancellationToken ct)
    {
        await _collection.DeleteOneAsync(p => p.Id == id, ct);
    }
}
