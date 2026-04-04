using InventoryManager.Domain.Entities;
using InventoryManager.Domain.Interfaces;
using MongoDB.Driver;

namespace InventoryManager.Infrastructure.Repositories;

public sealed class AccountRepository(IMongoDatabase database) : IAccountRepository
{
    private readonly IMongoCollection<Account> _collection = database.GetCollection<Account>("accounts");

    public async Task<IEnumerable<Account>> GetAllAsync(CancellationToken ct)
    {
        return await _collection.Find(FilterDefinition<Account>.Empty).ToListAsync(ct);
    }

    public async Task<Account?> GetByIdAsync(string id, CancellationToken ct)
    {
        return await _collection.Find(a => a.Id == id).FirstOrDefaultAsync(ct);
    }

    public async Task<Account> AddAsync(Account account, CancellationToken ct)
    {
        await _collection.InsertOneAsync(account, cancellationToken: ct);
        return account;
    }

    public async Task<Account> UpdateAsync(Account account, CancellationToken ct)
    {
        await _collection.ReplaceOneAsync(a => a.Id == account.Id, account, cancellationToken: ct);
        return account;
    }

    public async Task DeleteAsync(string id, CancellationToken ct)
    {
        await _collection.DeleteOneAsync(a => a.Id == id, ct);
    }
}
