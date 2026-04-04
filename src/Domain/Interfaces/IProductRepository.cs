using InventoryManager.Domain.Entities;

namespace InventoryManager.Domain.Interfaces;

public interface IProductRepository
{
    Task<(IEnumerable<Product> Items, int Total)> GetAllAsync(string? search, int page, int pageSize, CancellationToken ct);
    Task<Product?> GetByIdAsync(string id, CancellationToken ct);
    Task<Product> AddAsync(Product product, CancellationToken ct);
    Task<Product> UpdateAsync(Product product, CancellationToken ct);
    Task DeleteAsync(string id, CancellationToken ct);
}
