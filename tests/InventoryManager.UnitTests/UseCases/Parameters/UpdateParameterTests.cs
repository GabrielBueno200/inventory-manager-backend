using FluentAssertions;
using FluentValidation;
using InventoryManager.Application.UseCases.Parameters.UpdateParameter;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.UnitTests.Fakes;

namespace InventoryManager.UnitTests.UseCases.Parameters;

public sealed class UpdateParameterTests
{
    private readonly FakeStockParameterRepository _repository = new();
    private readonly IValidator<UpdateParameterInput> _validator = new UpdateParameterValidator();

    private UpdateParameter CreateSut() => new(_repository, _validator);

    [Fact]
    public async Task ExecuteAsync_WhenValueIsUpdated_ShouldReturnUpdatedOutput()
    {
        var input = new UpdateParameterInput("param-normal", 30, null);

        var result = await CreateSut().ExecuteAsync(input, default);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Value.Should().Be(30);
    }

    [Fact]
    public async Task ExecuteAsync_WhenColorIsUpdated_ShouldReturnUpdatedOutput()
    {
        var input = new UpdateParameterInput("param-normal", null, "#ffffff");

        var result = await CreateSut().ExecuteAsync(input, default);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Color.Should().Be("#ffffff");
    }

    [Fact]
    public async Task ExecuteAsync_WhenParameterDoesNotExist_ShouldReturnNotFound()
    {
        var input = new UpdateParameterInput("nonexistent", 10, null);

        var result = await CreateSut().ExecuteAsync(input, default);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.NotFound);
    }
}
