using FluentAssertions;
using InventoryManager.Application.UseCases.Accounts.ListAccounts;
using InventoryManager.Domain.Entities;
using InventoryManager.UnitTests.Fakes;

namespace InventoryManager.UnitTests.UseCases.Accounts;

public sealed class ListAccountsTests
{
    [Fact]
    public async Task ExecuteAsync_WhenRepositoryHasAccounts_ShouldReturnAll()
    {
        var acc1 = new Account("Loja A");
        var acc2 = new Account("Loja B");
        typeof(Account).GetProperty("Id")!.SetValue(acc1, "1");
        typeof(Account).GetProperty("Id")!.SetValue(acc2, "2");

        var repo = new FakeAccountRepository([acc1, acc2]);

        var result = await new ListAccounts(repo).ExecuteAsync(default);

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task ExecuteAsync_WhenRepositoryIsEmpty_ShouldReturnEmptyCollection()
    {
        var result = await new ListAccounts(new FakeAccountRepository()).ExecuteAsync(default);

        result.Should().BeEmpty();
    }
}
