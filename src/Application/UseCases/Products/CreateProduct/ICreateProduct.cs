namespace InventoryManager.Application.UseCases.Products.CreateProduct;

using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;

public interface ICreateProduct
{
    Task<Result<ProductOutput>> ExecuteAsync(CreateProductInput input, CancellationToken ct);
}
