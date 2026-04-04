using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Application.Mapping;
using InventoryManager.Domain.Entities;
using InventoryManager.Domain.Interfaces;

namespace InventoryManager.Application.UseCases.Products.ListProducts;

public sealed class ListProducts(IProductRepository productRepository, IStockParameterRepository parameterRepository) : IListProducts
{
    public async Task<PagedOutput<ProductOutput>> ExecuteAsync(ListProductsInput input, CancellationToken ct)
    {
        var page = Math.Max(1, input.Page);
        var pageSize = Math.Max(1, input.PageSize);

        var (allItems, _) = await productRepository.GetAllAsync(input.Search, 1, int.MaxValue, ct);

        IEnumerable<Product> filtered = allItems;

        if (!string.IsNullOrEmpty(input.State) && input.State != "all")
        {
            var parameters = (await parameterRepository.GetAllAsync(ct)).ToList();
            var normalThreshold = parameters.FirstOrDefault(p => p.Id == "param-normal")?.Value ?? 20;
            var mediumThreshold = parameters.FirstOrDefault(p => p.Id == "param-medium")?.Value ?? 10;

            filtered = input.State switch
            {
                "normal" => allItems.Where(p => p.Quantity >= normalThreshold),
                "medium" => allItems.Where(p => p.Quantity >= mediumThreshold && p.Quantity < normalThreshold),
                "low" => allItems.Where(p => p.Quantity >= 0 && p.Quantity < mediumThreshold),
                "negative" => allItems.Where(p => p.Quantity < 0),
                _ => allItems,
            };
        }

        var filteredList = filtered.ToList();
        var total = filteredList.Count;
        var totalPages = (int)Math.Ceiling(total / (double)pageSize);
        var data = filteredList.Skip((page - 1) * pageSize).Take(pageSize);

        return new PagedOutput<ProductOutput>(data.Select(ProductMapper.ToOutput), page, pageSize, total, totalPages);
    }
}
