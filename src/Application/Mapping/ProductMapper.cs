namespace InventoryManager.Application.Mapping;

using InventoryManager.Domain.Entities;

public record ProductOutput(
    string Id,
    string Name,
    string? Description,
    string? ImageUrl,
    int Quantity,
    IReadOnlyList<string> AccountIds,
    DateTime? LastEntryAt,
    DateTime? LastExitAt);

public static class ProductMapper
{
    public static ProductOutput ToOutput(Product product) =>
        new(
            product.Id,
            product.Name,
            product.Description,
            product.ImageUrl,
            product.Quantity,
            product.AccountIds,
            product.LastEntryAt,
            product.LastExitAt);
}
