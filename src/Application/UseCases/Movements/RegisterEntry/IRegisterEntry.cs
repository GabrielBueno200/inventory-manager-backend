namespace InventoryManager.Application.UseCases.Movements.RegisterEntry;

using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;

public interface IRegisterEntry
{
    Task<Result<MovementOutput>> ExecuteAsync(RegisterEntryInput input, CancellationToken ct);
}
