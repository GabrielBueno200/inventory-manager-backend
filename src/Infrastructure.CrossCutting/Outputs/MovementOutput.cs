namespace InventoryManager.CrossCutting.Outputs;

public record MovementOutput(
    string Id,
    string ProductId,
    string AccountId,
    string Type,
    int Quantity,
    string? Notes,
    DateTime CreatedAt,
    int PreviousBalance,
    int ResultingBalance);
