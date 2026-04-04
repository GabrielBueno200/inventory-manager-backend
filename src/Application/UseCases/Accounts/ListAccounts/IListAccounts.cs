namespace InventoryManager.Application.UseCases.Accounts.ListAccounts;

using InventoryManager.Application.Mapping;

public interface IListAccounts
{
    Task<IEnumerable<AccountOutput>> ExecuteAsync(CancellationToken ct);
}
