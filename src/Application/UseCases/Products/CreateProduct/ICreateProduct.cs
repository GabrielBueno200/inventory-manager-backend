using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.CrossCutting.Outputs;

namespace InventoryManager.Application.UseCases.Products.CreateProduct;

public interface ICreateProduct
{
    Task<Result<ProductOutput>> ExecuteAsync(CreateProductInput input, CancellationToken ct);
}
