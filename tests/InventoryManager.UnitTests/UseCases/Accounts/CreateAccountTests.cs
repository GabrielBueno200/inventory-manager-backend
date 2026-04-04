using FluentAssertions;
using FluentValidation;
using InventoryManager.Application.UseCases.Accounts.CreateAccount;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.UnitTests.Fakes;

namespace InventoryManager.UnitTests.UseCases.Accounts;

public sealed class CreateAccountTests
{
    private readonly FakeAccountRepository _repository = new();
    private readonly IValidator<CreateAccountInput> _validator = new CreateAccountValidator();

    private CreateAccount CreateSut() => new(_repository, _validator);

    [Fact]
    public async Task ExecuteAsync_WhenInputIsValid_ShouldReturnSuccessWithAccountOutput()
    {
        var input = new CreateAccountInput("Loja Principal");

        var result = await CreateSut().ExecuteAsync(input, default);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Name.Should().Be("Loja Principal");
        result.Value.Id.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task ExecuteAsync_WhenNameIsEmpty_ShouldReturnValidationError()
    {
        var input = new CreateAccountInput(string.Empty);

        var result = await CreateSut().ExecuteAsync(input, default);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.Validation);
    }

    [Fact]
    public async Task ExecuteAsync_WhenNameExceedsMaxLength_ShouldReturnValidationError()
    {
        var input = new CreateAccountInput(new string('A', 101));

        var result = await CreateSut().ExecuteAsync(input, default);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.Validation);
    }
}
