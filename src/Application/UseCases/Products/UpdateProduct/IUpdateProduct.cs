using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.CrossCutting.Outputs;

namespace InventoryManager.Application.UseCases.Products.UpdateProduct;

public interface IUpdateProduct
{
    Task<Result<ProductOutput>> ExecuteAsync(UpdateProductInput input, CancellationToken ct);
}
