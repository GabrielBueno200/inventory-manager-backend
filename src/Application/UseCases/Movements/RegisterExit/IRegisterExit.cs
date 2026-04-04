namespace InventoryManager.Application.UseCases.Movements.RegisterExit;

using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;

public interface IRegisterExit
{
    Task<Result<MovementOutput>> ExecuteAsync(RegisterExitInput input, CancellationToken ct);
}
