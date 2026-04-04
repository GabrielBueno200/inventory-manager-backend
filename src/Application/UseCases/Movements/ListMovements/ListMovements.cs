using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Domain.Enums;
using InventoryManager.Domain.Interfaces;

namespace InventoryManager.Application.UseCases.Movements.ListMovements;

public sealed class ListMovements(IStockMovementRepository repository) : IListMovements
{
    public async Task<PagedOutput<MovementOutput>> ExecuteAsync(ListMovementsInput input, CancellationToken ct)
    {
        var page = Math.Max(1, input.Page);
        var pageSize = Math.Max(1, input.PageSize);

        MovementType? movementType = input.Type?.ToUpperInvariant() switch
        {
            "ENTRY" => MovementType.Entry,
            "EXIT" => MovementType.Exit,
            _ => null,
        };

        var paged = await repository.GetByProductIdAsync(
            input.ProductId,
            input.From,
            input.To,
            movementType,
            input.AccountId,
            input.SortBy,
            input.SortOrder,
            page,
            pageSize,
            ct);

        return new PagedOutput<MovementOutput>(
            paged.Data.Select(m => m.ToOutput()),
            paged.Page,
            paged.PageSize,
            paged.Total,
            paged.TotalPages);
    }
}
