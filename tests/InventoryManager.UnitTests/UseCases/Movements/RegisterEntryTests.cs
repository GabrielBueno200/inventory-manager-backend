using FluentAssertions;
using FluentValidation;
using InventoryManager.Application.UseCases.Movements.RegisterEntry;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.Domain.Entities;
using InventoryManager.Domain.Enums;
using InventoryManager.UnitTests.Fakes;

namespace InventoryManager.UnitTests.UseCases.Movements;

public sealed class RegisterEntryTests
{
    private readonly FakeStockMovementRepository _movementRepo = new();
    private readonly IValidator<RegisterEntryInput> _validator = new RegisterEntryValidator();

    private static FakeProductRepository RepoWithProduct(out string id)
    {
        var product = new Product("Produto A", null, ["acc-1"]);
        typeof(Product).GetProperty("Id")!.SetValue(product, "prod-1");
        id = "prod-1";
        return new FakeProductRepository([product]);
    }

    private RegisterEntry CreateSut(FakeProductRepository productRepo) =>
        new(productRepo, _movementRepo, _validator);

    [Fact]
    public async Task ExecuteAsync_WhenInputIsValid_ShouldReturnEntryMovementAndUpdateQuantity()
    {
        var productRepo = RepoWithProduct(out var productId);
        var input = new RegisterEntryInput(productId, 10, null);

        var result = await CreateSut(productRepo).ExecuteAsync(input, default);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Type.Should().Be("entry");
        result.Value.Quantity.Should().Be(10);
        result.Value.PreviousBalance.Should().Be(0);
        result.Value.ResultingBalance.Should().Be(10);

        var product = await productRepo.GetByIdAsync(productId, default);
        product!.Quantity.Should().Be(10);
    }

    [Fact]
    public async Task ExecuteAsync_WhenProductDoesNotExist_ShouldReturnNotFound()
    {
        var input = new RegisterEntryInput("nonexistent", 5, null);

        var result = await CreateSut(new FakeProductRepository()).ExecuteAsync(input, default);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.NotFound);
    }

    [Fact]
    public async Task ExecuteAsync_WhenQuantityIsZero_ShouldReturnValidationError()
    {
        var productRepo = RepoWithProduct(out var productId);
        var input = new RegisterEntryInput(productId, 0, null);

        var result = await CreateSut(productRepo).ExecuteAsync(input, default);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.Validation);
    }
}
