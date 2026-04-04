using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.CrossCutting.Outputs;

namespace InventoryManager.Application.UseCases.Movements.RegisterExit;

public interface IRegisterExit
{
    Task<Result<MovementOutput>> ExecuteAsync(RegisterExitInput input, CancellationToken ct);
}
