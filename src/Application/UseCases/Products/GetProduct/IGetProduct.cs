namespace InventoryManager.Application.UseCases.Products.GetProduct;

using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;

public interface IGetProduct
{
    Task<Result<ProductOutput>> ExecuteAsync(string id, CancellationToken ct);
}
