using InventoryManager.Domain.Enums;

namespace InventoryManager.Domain.Entities;

public sealed class StockMovement
{
    // Used by the infrastructure layer (MongoDB deserialization) via reflection.
    private StockMovement() { }

    public string Id { get; private set; } = string.Empty;
    public string ProductId { get; private set; } = string.Empty;
    public string AccountId { get; private set; } = string.Empty;
    public MovementType Type { get; private set; }
    public int Quantity { get; private set; }
    public string? Notes { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public int PreviousBalance { get; private set; }
    public int ResultingBalance { get; private set; }

    internal static StockMovement Create(
        string productId,
        string accountId,
        MovementType type,
        int quantity,
        string? notes,
        DateTime createdAt,
        int previousBalance,
        int resultingBalance) =>
        new()
        {
            ProductId = productId,
            AccountId = accountId,
            Type = type,
            Quantity = quantity,
            Notes = notes,
            CreatedAt = createdAt,
            PreviousBalance = previousBalance,
            ResultingBalance = resultingBalance,
        };

    // Called exclusively by the infrastructure layer to rehydrate a persisted entity.
    internal void SetId(string id) => Id = id;
}
