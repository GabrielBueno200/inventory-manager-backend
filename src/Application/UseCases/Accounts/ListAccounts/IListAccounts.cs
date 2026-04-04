using InventoryManager.Application.Mapping;

namespace InventoryManager.Application.UseCases.Accounts.ListAccounts;

public interface IListAccounts
{
    Task<IEnumerable<AccountOutput>> ExecuteAsync(CancellationToken ct);
}
