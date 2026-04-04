using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Domain.Entities;

namespace InventoryManager.Application.Mapping;

public static class StockParameterMapper
{
    extension(StockParameter parameter)
    {
        public ParameterOutput ToOutput() =>
            new(parameter.Id, parameter.Name, parameter.Value, parameter.Color);
    }
}
