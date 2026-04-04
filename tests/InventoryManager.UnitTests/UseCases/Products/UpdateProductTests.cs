using FluentAssertions;
using FluentValidation;
using InventoryManager.Application.UseCases.Products.UpdateProduct;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.Domain.Entities;
using InventoryManager.UnitTests.Fakes;

namespace InventoryManager.UnitTests.UseCases.Products;

public sealed class UpdateProductTests
{
    private readonly IValidator<UpdateProductInput> _validator = new UpdateProductValidator();

    private UpdateProduct CreateSut(FakeProductRepository repo) => new(repo, _validator);

    private static FakeProductRepository RepoWithProduct(out string id)
    {
        var product = new Product("Produto A", null, ["acc-1"]);
        typeof(Product).GetProperty("Id")!.SetValue(product, "prod-1");
        id = "prod-1";
        return new FakeProductRepository([product]);
    }

    [Fact]
    public async Task ExecuteAsync_WhenProductExists_ShouldReturnUpdatedOutput()
    {
        var repo = RepoWithProduct(out var id);
        var input = new UpdateProductInput(id, "Produto B", "Nova desc", ["acc-2"]);

        var result = await CreateSut(repo).ExecuteAsync(input, default);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Name.Should().Be("Produto B");
    }

    [Fact]
    public async Task ExecuteAsync_WhenProductDoesNotExist_ShouldReturnNotFound()
    {
        var repo = new FakeProductRepository();
        var input = new UpdateProductInput("nonexistent", "Produto B", null, ["acc-1"]);

        var result = await CreateSut(repo).ExecuteAsync(input, default);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.NotFound);
    }

    [Fact]
    public async Task ExecuteAsync_WhenNameIsEmpty_ShouldReturnValidationError()
    {
        var repo = RepoWithProduct(out var id);
        var input = new UpdateProductInput(id, string.Empty, null, ["acc-1"]);

        var result = await CreateSut(repo).ExecuteAsync(input, default);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.Validation);
    }
}
