namespace InventoryManager.Domain.Entities;

public sealed class Account
{
    // Used by the infrastructure layer (MongoDB deserialization) via reflection.
    private Account() { }

    public Account(string name)
    {
        Name = name;
    }

    public string Id { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;

    public void UpdateName(string name) => Name = name;

    // Called exclusively by the infrastructure layer to rehydrate a persisted entity.
    internal void SetId(string id) => Id = id;
}
