using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Domain.Entities;

namespace InventoryManager.Application.Mapping;

public static class StockParameterMapper
{
    public static ParameterOutput ToOutput(StockParameter parameter) =>
        new(parameter.Id, parameter.Name, parameter.Value, parameter.Color);
}
