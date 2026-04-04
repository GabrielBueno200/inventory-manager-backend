using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.CrossCutting.Outputs;

namespace InventoryManager.Application.UseCases.Products.GetProduct;

public interface IGetProduct
{
    Task<Result<ProductOutput>> ExecuteAsync(string id, CancellationToken ct);
}
