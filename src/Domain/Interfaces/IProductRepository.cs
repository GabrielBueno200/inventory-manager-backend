using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Domain.Entities;

namespace InventoryManager.Domain.Interfaces;

public interface IProductRepository
{
    Task<PagedOutput<Product>> GetAllAsync(string? search, string? state, int? normalThreshold, int? mediumThreshold, int page, int pageSize, CancellationToken ct);
    Task<Product?> GetByIdAsync(string id, CancellationToken ct);
    Task<Product> AddAsync(Product product, CancellationToken ct);
    Task<Product> UpdateAsync(Product product, CancellationToken ct);
    Task DeleteAsync(string id, CancellationToken ct);
}
