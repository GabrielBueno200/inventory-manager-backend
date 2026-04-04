using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.CrossCutting.Outputs;

namespace InventoryManager.Application.UseCases.Products.DeleteProduct;

public interface IDeleteProduct
{
    Task<Result<bool>> ExecuteAsync(string id, CancellationToken ct);
}
