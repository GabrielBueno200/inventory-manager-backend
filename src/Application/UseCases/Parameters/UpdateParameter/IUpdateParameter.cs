using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;

namespace InventoryManager.Application.UseCases.Parameters.UpdateParameter;

public interface IUpdateParameter
{
    Task<Result<ParameterOutput>> ExecuteAsync(UpdateParameterInput input, CancellationToken ct);
}
