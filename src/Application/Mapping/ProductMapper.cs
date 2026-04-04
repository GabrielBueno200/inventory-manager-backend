using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Domain.Entities;

namespace InventoryManager.Application.Mapping;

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
