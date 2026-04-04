namespace InventoryManager.Application.UseCases.Products.CreateProduct;

public record CreateProductInput(string Name, string? Description, List<string> AccountIds);
