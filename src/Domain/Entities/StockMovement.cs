using InventoryManager.Domain.Enums;

namespace InventoryManager.Domain.Entities;

public sealed class StockMovement(
    string productId,
    string accountId,
    MovementType type,
    int quantity,
    string? notes,
    DateTime createdAt,
    int previousBalance,
    int resultingBalance)
{
    public string Id { get; private set; } = string.Empty;
    public string ProductId { get; private set; } = productId;
    public string AccountId { get; private set; } = accountId;
    public MovementType Type { get; private set; } = type;
    public int Quantity { get; private set; } = quantity;
    public string? Notes { get; private set; } = notes;
    public DateTime CreatedAt { get; private set; } = createdAt;
    public int PreviousBalance { get; private set; } = previousBalance;
    public int ResultingBalance { get; private set; } = resultingBalance;
}
