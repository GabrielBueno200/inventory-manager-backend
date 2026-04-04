using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;

namespace InventoryManager.Application.UseCases.Accounts.ListAccounts;

public interface IListAccounts
{
    Task<IEnumerable<AccountOutput>> ExecuteAsync(CancellationToken ct);
}
