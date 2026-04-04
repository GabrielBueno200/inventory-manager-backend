namespace InventoryManager.Application.UseCases.Movements.RegisterEntry;

public record RegisterEntryInput(string ProductId, int Quantity, string? Notes);
