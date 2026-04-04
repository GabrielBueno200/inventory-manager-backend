using FluentAssertions;
using InventoryManager.Application.UseCases.Accounts.DeleteAccount;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.Domain.Entities;
using InventoryManager.UnitTests.Fakes;

namespace InventoryManager.UnitTests.UseCases.Accounts;

public sealed class DeleteAccountTests
{
    private static FakeAccountRepository RepoWithAccount(out string id)
    {
        var account = new Account("Loja A");
        typeof(Account).GetProperty("Id")!.SetValue(account, "acc-1");
        id = "acc-1";
        return new FakeAccountRepository([account]);
    }

    [Fact]
    public async Task ExecuteAsync_WhenAccountExists_ShouldReturnSuccess()
    {
        var repo = RepoWithAccount(out var id);

        var result = await new DeleteAccount(repo).ExecuteAsync(id, default);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeTrue();
    }

    [Fact]
    public async Task ExecuteAsync_WhenAccountDoesNotExist_ShouldReturnNotFound()
    {
        var repo = new FakeAccountRepository();

        var result = await new DeleteAccount(repo).ExecuteAsync("nonexistent", default);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.NotFound);
    }
}
