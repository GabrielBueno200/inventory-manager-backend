namespace InventoryManager.Application.UseCases.Movements.ListMovements;

using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Application.Mapping;
using InventoryManager.Domain.Enums;
using InventoryManager.Domain.Interfaces;

public sealed class ListMovements(IStockMovementRepository repository) : IListMovements
{
    public async Task<PagedOutput<MovementOutput>> ExecuteAsync(ListMovementsInput input, CancellationToken ct)
    {
        var page = Math.Max(1, input.Page);
        var pageSize = Math.Max(1, input.PageSize);

        MovementType? movementType = input.Type?.ToLower() switch
        {
            "entry" => MovementType.Entry,
            "exit" => MovementType.Exit,
            _ => null,
        };

        var (items, total) = await repository.GetByProductIdAsync(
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

        var totalPages = (int)Math.Ceiling(total / (double)pageSize);

        return new PagedOutput<MovementOutput>(
            items.Select(StockMovementMapper.ToOutput),
            page,
            pageSize,
            total,
            totalPages);
    }
}
