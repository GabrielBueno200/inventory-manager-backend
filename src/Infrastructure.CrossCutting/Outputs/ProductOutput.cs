namespace InventoryManager.CrossCutting.Outputs;

public record ProductOutput(
    string Id,
    string Name,
    string? Description,
    string? ImageUrl,
    int Quantity,
    IEnumerable<string> AccountIds,
    DateTime? LastEntryAt,
    DateTime? LastExitAt);
