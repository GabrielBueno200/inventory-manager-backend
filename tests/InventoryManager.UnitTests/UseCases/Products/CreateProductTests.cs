using FluentAssertions;
using FluentValidation;
using InventoryManager.Application.UseCases.Products.CreateProduct;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.UnitTests.Fakes;

namespace InventoryManager.UnitTests.UseCases.Products;

public sealed class CreateProductTests
{
    private readonly FakeProductRepository _repository = new();
    private readonly IValidator<CreateProductInput> _validator = new CreateProductValidator();

    private CreateProduct CreateSut() => new(_repository, _validator);

    [Fact]
    public async Task ExecuteAsync_WhenInputIsValid_ShouldReturnSuccessWithProductOutput()
    {
        var input = new CreateProductInput("Produto A", "Descrição", ["acc-1"]);

        var result = await CreateSut().ExecuteAsync(input, default);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Name.Should().Be("Produto A");
        result.Value.Id.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task ExecuteAsync_WhenNameIsEmpty_ShouldReturnValidationError()
    {
        var input = new CreateProductInput(string.Empty, null, ["acc-1"]);

        var result = await CreateSut().ExecuteAsync(input, default);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.Validation);
    }

    [Fact]
    public async Task ExecuteAsync_WhenAccountIdsIsEmpty_ShouldReturnValidationError()
    {
        var input = new CreateProductInput("Produto A", null, []);

        var result = await CreateSut().ExecuteAsync(input, default);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.Validation);
    }
}
