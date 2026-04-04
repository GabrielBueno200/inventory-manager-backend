namespace InventoryManager.Domain.Entities;

using InventoryManager.Domain.Enums;

public sealed class Product
{
    // Used by the infrastructure layer (MongoDB deserialization) via reflection.
    private Product() { }

    public string Id { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? ImageUrl { get; private set; }
    public int Quantity { get; private set; }
    public IReadOnlyList<string> AccountIds { get; private set; } = [];
    public DateTime? LastEntryAt { get; private set; }
    public DateTime? LastExitAt { get; private set; }

    public static Product Create(string name, string? description, IReadOnlyList<string> accountIds) =>
        new()
        {
            Name = name,
            Description = description,
            Quantity = 0,
            AccountIds = accountIds,
        };

    public void UpdateDetails(string name, string? description, IReadOnlyList<string> accountIds)
    {
        Name = name;
        Description = description;
        AccountIds = accountIds;
    }

    /// <summary>
    /// Registers a stock entry. Increments the quantity and returns the resulting movement.
    /// </summary>
    public StockMovement RegisterEntry(int quantity, string? notes, DateTime now)
    {
        var previousBalance = Quantity;
        var resultingBalance = previousBalance + quantity;

        Quantity = resultingBalance;
        LastEntryAt = now;

        return StockMovement.Create(
            Id,
            accountId: "manual",
            MovementType.Entry,
            quantity,
            notes,
            now,
            previousBalance,
            resultingBalance);
    }

    /// <summary>
    /// Registers a stock exit. Decrements the quantity and returns the resulting movement.
    /// Negative quantities are valid (reserve stock).
    /// </summary>
    public StockMovement RegisterExit(string accountId, int quantity, string? notes, DateTime now)
    {
        var previousBalance = Quantity;
        var resultingBalance = previousBalance - quantity;

        Quantity = resultingBalance;
        LastExitAt = now;

        return StockMovement.Create(
            Id,
            accountId,
            MovementType.Exit,
            quantity,
            notes,
            now,
            previousBalance,
            resultingBalance);
    }

    // Called exclusively by the infrastructure layer to rehydrate a persisted entity.
    internal void SetId(string id) => Id = id;
}
