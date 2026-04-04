using FluentAssertions;
using FluentValidation;
using InventoryManager.Application.UseCases.Movements.RegisterExit;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.Domain.Entities;
using InventoryManager.UnitTests.Fakes;

namespace InventoryManager.UnitTests.UseCases.Movements;

public sealed class RegisterExitTests
{
    private readonly FakeStockMovementRepository _movementRepo = new();
    private readonly IValidator<RegisterExitInput> _validator = new RegisterExitValidator();

    private static FakeProductRepository RepoWithProduct(out string id, int initialQuantity = 20)
    {
        var product = new Product("Produto A", null, ["acc-1"]);
        typeof(Product).GetProperty("Id")!.SetValue(product, "prod-1");
        typeof(Product).GetProperty("Quantity")!.SetValue(product, initialQuantity);
        id = "prod-1";
        return new FakeProductRepository([product]);
    }

    private RegisterExit CreateSut(FakeProductRepository productRepo) =>
        new(productRepo, _movementRepo, _validator);

    [Fact]
    public async Task ExecuteAsync_WhenInputIsValid_ShouldReturnExitMovementAndDecrementQuantity()
    {
        var productRepo = RepoWithProduct(out var productId, initialQuantity: 20);
        var input = new RegisterExitInput(productId, "acc-1", 5, null);

        var result = await CreateSut(productRepo).ExecuteAsync(input, default);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Type.Should().Be("exit");
        result.Value.Quantity.Should().Be(5);
        result.Value.PreviousBalance.Should().Be(20);
        result.Value.ResultingBalance.Should().Be(15);

        var product = await productRepo.GetByIdAsync(productId, default);
        product!.Quantity.Should().Be(15);
    }

    [Fact]
    public async Task ExecuteAsync_WhenExitCausesNegativeQuantity_ShouldSucceedWithNegativeBalance()
    {
        var productRepo = RepoWithProduct(out var productId, initialQuantity: 3);
        var input = new RegisterExitInput(productId, "acc-1", 10, null);

        var result = await CreateSut(productRepo).ExecuteAsync(input, default);

        result.IsSuccess.Should().BeTrue();
        result.Value!.ResultingBalance.Should().Be(-7);
    }

    [Fact]
    public async Task ExecuteAsync_WhenProductDoesNotExist_ShouldReturnNotFound()
    {
        var input = new RegisterExitInput("nonexistent", "acc-1", 5, null);

        var result = await CreateSut(new FakeProductRepository()).ExecuteAsync(input, default);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.NotFound);
    }

    [Fact]
    public async Task ExecuteAsync_WhenAccountIdIsEmpty_ShouldReturnValidationError()
    {
        var productRepo = RepoWithProduct(out var productId);
        var input = new RegisterExitInput(productId, string.Empty, 5, null);

        var result = await CreateSut(productRepo).ExecuteAsync(input, default);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.Validation);
    }
}
