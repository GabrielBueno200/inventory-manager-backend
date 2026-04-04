namespace InventoryManager.Application.UseCases.Products.ListProducts;

public record ListProductsInput(string? Search, string? State, int Page, int PageSize);
