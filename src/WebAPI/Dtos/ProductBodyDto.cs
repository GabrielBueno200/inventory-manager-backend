namespace InventoryManager.WebAPI.Dtos;

public record RegisterEntryBody(int Quantity, string? Notes);

public record RegisterExitBody(string AccountId, int Quantity, string? Notes);

public record UpdateProductBody(string Name, string? Description, IEnumerable<string> AccountIds);
