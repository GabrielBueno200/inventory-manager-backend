using InventoryManager.CrossCutting.Outputs;

namespace InventoryManager.Application.UseCases.Products.ListProducts;

public interface IListProducts
{
    Task<PagedOutput<ProductOutput>> ExecuteAsync(ListProductsInput input, CancellationToken ct);
}
