using FluentAssertions;
using InventoryManager.Application.UseCases.Products.DeleteProduct;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.Domain.Entities;
using InventoryManager.UnitTests.Fakes;

namespace InventoryManager.UnitTests.UseCases.Products;

public sealed class DeleteProductTests
{
    private static FakeProductRepository RepoWithProduct(out string id)
    {
        var product = new Product("Produto A", null, ["acc-1"]);
        typeof(Product).GetProperty("Id")!.SetValue(product, "prod-1");
        id = "prod-1";
        return new FakeProductRepository([product]);
    }

    [Fact]
    public async Task ExecuteAsync_WhenProductExists_ShouldReturnSuccess()
    {
        var repo = RepoWithProduct(out var id);

        var result = await new DeleteProduct(repo).ExecuteAsync(id, default);

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task ExecuteAsync_WhenProductDoesNotExist_ShouldReturnNotFound()
    {
        var result = await new DeleteProduct(new FakeProductRepository()).ExecuteAsync("nonexistent", default);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.NotFound);
    }
}
