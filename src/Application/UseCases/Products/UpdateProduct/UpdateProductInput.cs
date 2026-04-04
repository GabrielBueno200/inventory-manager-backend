namespace InventoryManager.Application.UseCases.Products.UpdateProduct;

public record UpdateProductInput(string Id, string Name, string? Description, IEnumerable<string> AccountIds);
