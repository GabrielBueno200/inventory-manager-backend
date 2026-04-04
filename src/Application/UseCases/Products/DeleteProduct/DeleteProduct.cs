using InventoryManager.Domain.Interfaces;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.CrossCutting.Outputs;

namespace InventoryManager.Application.UseCases.Products.DeleteProduct;

public sealed class DeleteProduct(IProductRepository repository) : IDeleteProduct
{
    public async Task<Result<bool>> ExecuteAsync(string id, CancellationToken ct)
    {
        var product = await repository.GetByIdAsync(id, ct);
        if (product is null)
        {
            return Result<bool>.NotFound(DeleteProductConstants.NotFound);
        }

        await repository.DeleteAsync(id, ct);
        return Result<bool>.Success(true);
    }
}
