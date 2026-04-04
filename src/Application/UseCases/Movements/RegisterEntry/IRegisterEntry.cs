using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.CrossCutting.Outputs;

namespace InventoryManager.Application.UseCases.Movements.RegisterEntry;

public interface IRegisterEntry
{
    Task<Result<MovementOutput>> ExecuteAsync(RegisterEntryInput input, CancellationToken ct);
}
