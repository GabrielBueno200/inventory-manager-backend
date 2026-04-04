using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.Domain.Interfaces;

namespace InventoryManager.Application.UseCases.Products.GetProduct;

public sealed class GetProduct(IProductRepository repository) : IGetProduct
{
    public async Task<Result<ProductOutput>> ExecuteAsync(string id, CancellationToken ct)
    {
        var product = await repository.GetByIdAsync(id, ct);
        if (product is null)
        {
            return Result<ProductOutput>.NotFound(GetProductConstants.NotFound);
        }

        return Result<ProductOutput>.Success(ProductMapper.ToOutput(product));
    }
}
