using InventoryManager.Domain.Entities;
using InventoryManager.Domain.Interfaces;

namespace InventoryManager.UnitTests.Fakes;

public sealed class FakeStockParameterRepository : IStockParameterRepository
{
    private readonly Dictionary<string, StockParameter> _store = [];

    public FakeStockParameterRepository(IEnumerable<StockParameter>? seed = null)
    {
        foreach (var param in seed ?? DefaultSeed())
        {
            _store[param.Id] = param;
        }
    }

    public Task<IEnumerable<StockParameter>> GetAllAsync(CancellationToken ct) =>
        Task.FromResult<IEnumerable<StockParameter>>([.. _store.Values]);

    public Task<StockParameter?> GetByIdAsync(string id, CancellationToken ct) =>
        Task.FromResult(_store.GetValueOrDefault(id));

    public Task<StockParameter> UpdateAsync(StockParameter parameter, CancellationToken ct)
    {
        _store[parameter.Id] = parameter;
        return Task.FromResult(parameter);
    }

    private static IEnumerable<StockParameter> DefaultSeed() =>
    [
        new StockParameter("param-normal", "Estoque Normal", 20, "#16a34a"),
        new StockParameter("param-medium", "Estoque Médio",  10, "#d97706"),
        new StockParameter("param-low",    "Estoque Baixo",   0, "#dc2626"),
    ];
}
