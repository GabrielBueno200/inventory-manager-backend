using FluentAssertions;
using FluentValidation;
using InventoryManager.Application.UseCases.Accounts.UpdateAccount;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.Domain.Entities;
using InventoryManager.UnitTests.Fakes;

namespace InventoryManager.UnitTests.UseCases.Accounts;

public sealed class UpdateAccountTests
{
    private readonly IValidator<UpdateAccountInput> _validator = new UpdateAccountValidator();

    private UpdateAccount CreateSut(FakeAccountRepository repo) => new(repo, _validator);

    private static FakeAccountRepository RepoWithAccount(out string id)
    {
        var account = new Account("Loja A");
        typeof(Account).GetProperty("Id")!.SetValue(account, "acc-1");
        id = "acc-1";
        return new FakeAccountRepository([account]);
    }

    [Fact]
    public async Task ExecuteAsync_WhenAccountExists_ShouldReturnUpdatedOutput()
    {
        var repo = RepoWithAccount(out var id);
        var input = new UpdateAccountInput(id, "Loja B");

        var result = await CreateSut(repo).ExecuteAsync(input, default);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Name.Should().Be("Loja B");
    }

    [Fact]
    public async Task ExecuteAsync_WhenAccountDoesNotExist_ShouldReturnNotFound()
    {
        var repo = new FakeAccountRepository();
        var input = new UpdateAccountInput("nonexistent", "Loja B");

        var result = await CreateSut(repo).ExecuteAsync(input, default);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.NotFound);
    }

    [Fact]
    public async Task ExecuteAsync_WhenNameIsEmpty_ShouldReturnValidationError()
    {
        var repo = RepoWithAccount(out var id);
        var input = new UpdateAccountInput(id, string.Empty);

        var result = await CreateSut(repo).ExecuteAsync(input, default);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.Validation);
    }
}
