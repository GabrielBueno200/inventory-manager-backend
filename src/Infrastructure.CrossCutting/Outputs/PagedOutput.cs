namespace InventoryManager.CrossCutting.Outputs;

public record PagedOutput<T>(
    IEnumerable<T> Data,
    int Page,
    int PageSize,
    int Total,
    int TotalPages);

