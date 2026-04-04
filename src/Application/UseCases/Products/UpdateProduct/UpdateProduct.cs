namespace InventoryManager.Application.UseCases.Products.UpdateProduct;

using FluentValidation;
using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.Domain.Interfaces;

public sealed class UpdateProduct(IProductRepository repository, IValidator<UpdateProductInput> validator) : IUpdateProduct
{
    public async Task<Result<ProductOutput>> ExecuteAsync(UpdateProductInput input, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(input, ct);
        if (!validation.IsValid)
            return Result<ProductOutput>.ValidationError(validation.Errors[0].ErrorMessage);

        var product = await repository.GetByIdAsync(input.Id, ct);
        if (product is null)
            return Result<ProductOutput>.NotFound(UpdateProductConstants.NotFound);

        product.UpdateDetails(input.Name, input.Description, input.AccountIds);
        var updated = await repository.UpdateAsync(product, ct);
        return Result<ProductOutput>.Success(ProductMapper.ToOutput(updated));
    }
}
