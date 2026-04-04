using FluentValidation;
using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.Domain.Entities;
using InventoryManager.Domain.Interfaces;

namespace InventoryManager.Application.UseCases.Products.CreateProduct;

public sealed class CreateProduct(IProductRepository repository, IValidator<CreateProductInput> validator) : ICreateProduct
{
    public async Task<Result<ProductOutput>> ExecuteAsync(CreateProductInput input, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(input, ct);
        if (!validation.IsValid)
        {
            return Result<ProductOutput>.ValidationError(validation.Errors[0].ErrorMessage);
        }

        var product = Product.Create(input.Name, input.Description, input.AccountIds);
        var created = await repository.AddAsync(product, ct);
        return Result<ProductOutput>.Success(ProductMapper.ToOutput(created));
    }
}
