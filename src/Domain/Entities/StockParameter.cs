namespace InventoryManager.Domain.Entities;

public sealed class StockParameter(string id, string name, int value, string color)
{
    public string Id { get; private set; } = id;
    public string Name { get; private set; } = name;
    public int Value { get; private set; } = value;
    public string Color { get; private set; } = color;

    public void UpdateValue(int value) => Value = value;

    public void UpdateColor(string color) => Color = color;
}
