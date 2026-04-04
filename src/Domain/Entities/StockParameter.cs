namespace InventoryManager.Domain.Entities;

public sealed class StockParameter
{
    // Used by the infrastructure layer (MongoDB deserialization) via reflection.
    private StockParameter() { }

    public string Id { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public int Value { get; private set; }
    public string Color { get; private set; } = string.Empty;

    // Used by the infrastructure seed to create the fixed parameter records.
    internal static StockParameter Create(string id, string name, int value, string color) =>
        new() { Id = id, Name = name, Value = value, Color = color };

    public void UpdateValue(int value) => Value = value;

    public void UpdateColor(string color) => Color = color;
}
