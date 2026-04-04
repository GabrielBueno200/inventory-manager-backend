
using InventoryManager.Domain.Entities;

namespace InventoryManager.Domain.Interfaces;

public interface IStockParameterRepository
{
    Task<IEnumerable<StockParameter>> GetAllAsync(CancellationToken ct);
    Task<StockParameter?> GetByIdAsync(string id, CancellationToken ct);
    Task<StockParameter> UpdateAsync(StockParameter parameter, CancellationToken ct);
}
