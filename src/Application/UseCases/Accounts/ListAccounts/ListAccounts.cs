using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Domain.Interfaces;

namespace InventoryManager.Application.UseCases.Accounts.ListAccounts;

public sealed class ListAccounts(IAccountRepository repository) : IListAccounts
{
    public async Task<IEnumerable<AccountOutput>> ExecuteAsync(CancellationToken ct)
    {
        var accounts = await repository.GetAllAsync(ct);
        return accounts.Select(AccountMapper.ToOutput);
    }
}
