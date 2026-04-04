using InventoryManager.CrossCutting.Abstractions;

namespace InventoryManager.Application.UseCases.Products.DeleteProduct;

public interface IDeleteProduct
{
    Task<Result<bool>> ExecuteAsync(string id, CancellationToken ct);
}
