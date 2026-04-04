namespace InventoryManager.Application.UseCases.Products.ListProducts;

using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Application.Mapping;

public interface IListProducts
{
    Task<PagedOutput<ProductOutput>> ExecuteAsync(ListProductsInput input, CancellationToken ct);
}
