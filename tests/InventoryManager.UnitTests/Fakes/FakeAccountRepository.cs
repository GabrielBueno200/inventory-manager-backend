using InventoryManager.Domain.Entities;
using InventoryManager.Domain.Interfaces;

namespace InventoryManager.UnitTests.Fakes;

public sealed class FakeAccountRepository : IAccountRepository
{
    private readonly Dictionary<string, Account> _store = [];

    public FakeAccountRepository(IEnumerable<Account>? seed = null)
    {
        foreach (var account in seed ?? [])
        {
            _store[account.Id] = account;
        }
    }

    public Task<IEnumerable<Account>> GetAllAsync(CancellationToken ct) =>
        Task.FromResult<IEnumerable<Account>>([.. _store.Values]);

    public Task<Account?> GetByIdAsync(string id, CancellationToken ct) =>
        Task.FromResult(_store.GetValueOrDefault(id));

    public Task<Account> AddAsync(Account account, CancellationToken ct)
    {
        var id = Guid.NewGuid().ToString();
        SetPrivate(account, "Id", id);
        _store[id] = account;
        return Task.FromResult(account);
    }

    public Task<Account> UpdateAsync(Account account, CancellationToken ct)
    {
        _store[account.Id] = account;
        return Task.FromResult(account);
    }

    public Task DeleteAsync(string id, CancellationToken ct)
    {
        _store.Remove(id);
        return Task.CompletedTask;
    }

    private static void SetPrivate<T>(T obj, string propertyName, object value) =>
        typeof(T).GetProperty(propertyName)!.SetValue(obj, value);
}
