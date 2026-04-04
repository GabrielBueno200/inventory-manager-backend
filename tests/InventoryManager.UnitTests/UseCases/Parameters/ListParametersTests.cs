using FluentAssertions;
using InventoryManager.Application.UseCases.Parameters.ListParameters;
using InventoryManager.UnitTests.Fakes;

namespace InventoryManager.UnitTests.UseCases.Parameters;

public sealed class ListParametersTests
{
    [Fact]
    public async Task ExecuteAsync_ShouldReturnAllDefaultParameters()
    {
        var result = await new ListParameters(new FakeStockParameterRepository()).ExecuteAsync(default);

        result.Should().HaveCount(3);
        result.Should().Contain(p => p.Id == "param-normal");
        result.Should().Contain(p => p.Id == "param-medium");
        result.Should().Contain(p => p.Id == "param-low");
    }
}
