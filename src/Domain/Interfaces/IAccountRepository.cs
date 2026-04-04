namespace InventoryManager.Domain.Interfaces;

using InventoryManager.Domain.Entities;

public interface IAccountRepository
{
    Task<IEnumerable<Account>> GetAllAsync(CancellationToken ct);
    Task<Account?> GetByIdAsync(string id, CancellationToken ct);
    Task<Account> AddAsync(Account account, CancellationToken ct);
    Task<Account> UpdateAsync(Account account, CancellationToken ct);
    Task DeleteAsync(string id, CancellationToken ct);
}
