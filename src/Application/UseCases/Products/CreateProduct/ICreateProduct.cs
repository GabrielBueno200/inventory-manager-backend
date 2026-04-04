using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;

namespace InventoryManager.Application.UseCases.Products.CreateProduct;

public interface ICreateProduct
{
    Task<Result<ProductOutput>> ExecuteAsync(CreateProductInput input, CancellationToken ct);
}
