using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;

namespace InventoryManager.Application.UseCases.Movements.RegisterExit;

public interface IRegisterExit
{
    Task<Result<MovementOutput>> ExecuteAsync(RegisterExitInput input, CancellationToken ct);
}
