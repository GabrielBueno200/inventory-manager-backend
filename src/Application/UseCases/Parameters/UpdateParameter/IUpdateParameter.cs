using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.CrossCutting.Outputs;

namespace InventoryManager.Application.UseCases.Parameters.UpdateParameter;

public interface IUpdateParameter
{
    Task<Result<ParameterOutput>> ExecuteAsync(UpdateParameterInput input, CancellationToken ct);
}
