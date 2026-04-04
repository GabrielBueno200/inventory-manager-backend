using FluentAssertions;
using InventoryManager.Application.UseCases.Movements.ListMovements;
using InventoryManager.Domain.Entities;
using InventoryManager.UnitTests.Fakes;

namespace InventoryManager.UnitTests.UseCases.Movements;

public sealed class ListMovementsTests
{
    [Fact]
    public async Task ExecuteAsync_WhenMovementsExistForProduct_ShouldReturnPagedOutput()
    {
        var repo = new FakeStockMovementRepository();
        var product = new Product("Produto A", null, ["acc-1"]);
        typeof(Product).GetProperty("Id")!.SetValue(product, "prod-1");

        var movement = product.RegisterEntry(5, null, DateTime.UtcNow);
        await repo.AddAsync(movement, default);

        var input = new ListMovementsInput("prod-1", null, null, null, null, "createdAt", "desc", 1, 10);

        var result = await new ListMovements(repo).ExecuteAsync(input, default);

        result.Data.Should().HaveCount(1);
        result.Total.Should().Be(1);
    }

    [Fact]
    public async Task ExecuteAsync_WhenNoMovementsExist_ShouldReturnEmptyPagedOutput()
    {
        var repo = new FakeStockMovementRepository();
        var input = new ListMovementsInput("prod-1", null, null, null, null, "createdAt", "desc", 1, 10);

        var result = await new ListMovements(repo).ExecuteAsync(input, default);

        result.Data.Should().BeEmpty();
        result.Total.Should().Be(0);
    }
}
