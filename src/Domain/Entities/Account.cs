namespace InventoryManager.Domain.Entities;

public sealed class Account(string name)
{
    public string Id { get; private set; } = string.Empty;
    public string Name { get; private set; } = name;

    public void UpdateName(string name) => Name = name;
}
