namespace InventoryManager.Application.UseCases.Products.UpdateProduct;

using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;

public interface IUpdateProduct
{
    Task<Result<ProductOutput>> ExecuteAsync(UpdateProductInput input, CancellationToken ct);
}
