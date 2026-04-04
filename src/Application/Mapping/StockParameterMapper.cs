namespace InventoryManager.Application.Mapping;

using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Domain.Entities;

public static class StockParameterMapper
{
    public static ParameterOutput ToOutput(StockParameter parameter) =>
        new(parameter.Id, parameter.Name, parameter.Value, parameter.Color);
}
