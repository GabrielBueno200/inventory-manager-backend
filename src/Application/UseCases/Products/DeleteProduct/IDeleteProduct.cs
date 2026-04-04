namespace InventoryManager.Application.UseCases.Products.DeleteProduct;

using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.CrossCutting.Abstractions;

public interface IDeleteProduct
{
    Task<Result<bool>> ExecuteAsync(string id, CancellationToken ct);
}
