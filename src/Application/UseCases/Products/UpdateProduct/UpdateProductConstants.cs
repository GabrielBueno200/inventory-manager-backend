namespace InventoryManager.Application.UseCases.Products.UpdateProduct;

public static class UpdateProductConstants
{
    public const string NameRequired = "Name is required.";
    public const string NameTooLong = "Name must not exceed 100 characters.";
    public const string DescriptionTooLong = "Description must not exceed 500 characters.";
    public const string AccountIdsRequired = "At least one account ID is required.";
    public const string NotFound = "Product not found.";
}
