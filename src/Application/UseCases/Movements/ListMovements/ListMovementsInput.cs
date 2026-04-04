namespace InventoryManager.Application.UseCases.Movements.ListMovements;

public record ListMovementsInput(
    string ProductId,
    DateTime? From,
    DateTime? To,
    string? Type,
    string? AccountId,
    string SortBy,
    string SortOrder,
    int Page,
    int PageSize);
