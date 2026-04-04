namespace InventoryManager.Application.UseCases.Movements.RegisterExit;

public record RegisterExitInput(string ProductId, string AccountId, int Quantity, string? Notes);
