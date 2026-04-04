using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;

namespace InventoryManager.Application.UseCases.Movements.RegisterEntry;

public interface IRegisterEntry
{
    Task<Result<MovementOutput>> ExecuteAsync(RegisterEntryInput input, CancellationToken ct);
}
