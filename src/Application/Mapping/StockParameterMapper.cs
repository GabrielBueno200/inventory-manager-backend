
using InventoryManager.Domain.Entities;

namespace InventoryManager.Application.Mapping;

public record ParameterOutput(string Id, string Name, int Value, string Color);

public static class StockParameterMapper
{
    public static ParameterOutput ToOutput(StockParameter parameter) =>
        new(parameter.Id, parameter.Name, parameter.Value, parameter.Color);
}
