using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Domain.Entities;
using InventoryManager.Domain.Interfaces;

namespace InventoryManager.UnitTests.Fakes;

public sealed class FakeProductRepository : IProductRepository
{
    private readonly Dictionary<string, Product> _store = [];

    public FakeProductRepository(IEnumerable<Product>? seed = null)
    {
        foreach (var product in seed ?? [])
        {
            _store[product.Id] = product;
        }
    }

    public Task<PagedOutput<Product>> GetAllAsync(
        string? search, string? state, int? normalThreshold, int? mediumThreshold,
        int page, int pageSize, CancellationToken ct)
    {
        var items = _store.Values.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            items = items.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var list = items.ToList();
        var total = list.Count;
        var totalPages = pageSize > 0 ? (int)Math.Ceiling((double)total / pageSize) : 0;
        var data = list.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return Task.FromResult(new PagedOutput<Product>(data, page, pageSize, total, totalPages));
    }

    public Task<Product?> GetByIdAsync(string id, CancellationToken ct) =>
        Task.FromResult(_store.GetValueOrDefault(id));

    public Task<Product> AddAsync(Product product, CancellationToken ct)
    {
        var id = Guid.NewGuid().ToString();
        SetPrivate(product, "Id", id);
        _store[id] = product;
        return Task.FromResult(product);
    }

    public Task<Product> UpdateAsync(Product product, CancellationToken ct)
    {
        _store[product.Id] = product;
        return Task.FromResult(product);
    }

    public Task DeleteAsync(string id, CancellationToken ct)
    {
        _store.Remove(id);
        return Task.CompletedTask;
    }

    private static void SetPrivate<T>(T obj, string propertyName, object value) =>
        typeof(T).GetProperty(propertyName)!.SetValue(obj, value);
}
