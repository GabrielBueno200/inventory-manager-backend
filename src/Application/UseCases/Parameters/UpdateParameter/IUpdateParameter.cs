namespace InventoryManager.Application.UseCases.Parameters.UpdateParameter;

using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;

public interface IUpdateParameter
{
    Task<Result<ParameterOutput>> ExecuteAsync(UpdateParameterInput input, CancellationToken ct);
}
