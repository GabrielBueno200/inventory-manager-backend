using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;

namespace InventoryManager.Application.UseCases.Products.GetProduct;

public interface IGetProduct
{
    Task<Result<ProductOutput>> ExecuteAsync(string id, CancellationToken ct);
}
