using FluentValidation;
using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.Domain.Interfaces;

namespace InventoryManager.Application.UseCases.Movements.RegisterExit;

public sealed class RegisterExit(
    IProductRepository productRepository,
    IStockMovementRepository movementRepository,
    IValidator<RegisterExitInput> validator) : IRegisterExit
{
    public async Task<Result<MovementOutput>> ExecuteAsync(RegisterExitInput input, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(input, ct);
        if (!validation.IsValid)
        {
            return Result<MovementOutput>.ValidationError(validation.Errors[0].ErrorMessage);
        }

        var product = await productRepository.GetByIdAsync(input.ProductId, ct);
        if (product is null)
        {
            return Result<MovementOutput>.NotFound(RegisterExitConstants.ProductNotFound);
        }

        var movement = product.RegisterExit(input.AccountId, input.Quantity, input.Notes, DateTime.UtcNow);

        var created = await movementRepository.AddAsync(movement, ct);
        await productRepository.UpdateAsync(product, ct);

        return Result<MovementOutput>.Success(StockMovementMapper.ToOutput(created));
    }
}
