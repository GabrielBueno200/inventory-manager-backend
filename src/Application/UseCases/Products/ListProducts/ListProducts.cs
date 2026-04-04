using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Domain.Interfaces;

namespace InventoryManager.Application.UseCases.Products.ListProducts;

public sealed class ListProducts(IProductRepository productRepository, IStockParameterRepository parameterRepository) : IListProducts
{
    public async Task<PagedOutput<ProductOutput>> ExecuteAsync(ListProductsInput input, CancellationToken ct)
    {
        var page = Math.Max(1, input.Page);
        var pageSize = Math.Max(1, input.PageSize);

        int? normalThreshold = null;
        int? mediumThreshold = null;

        if (!string.IsNullOrEmpty(input.State) && input.State != "all")
        {
            var parameters = (await parameterRepository.GetAllAsync(ct)).ToList();
            normalThreshold = parameters.FirstOrDefault(p => p.Id == "param-normal")?.Value ?? 20;
            mediumThreshold = parameters.FirstOrDefault(p => p.Id == "param-medium")?.Value ?? 10;
        }

        var paged = await productRepository.GetAllAsync(input.Search, input.State, normalThreshold, mediumThreshold, page, pageSize, ct);

        return new PagedOutput<ProductOutput>(
            paged.Data.Select(p => p.ToOutput()),
            paged.Page,
            paged.PageSize,
            paged.Total,
            paged.TotalPages);
    }
}
