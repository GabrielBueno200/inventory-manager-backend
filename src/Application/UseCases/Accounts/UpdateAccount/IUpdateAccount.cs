namespace InventoryManager.Application.UseCases.Accounts.UpdateAccount;

using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;

public interface IUpdateAccount
{
    Task<Result<AccountOutput>> ExecuteAsync(UpdateAccountInput input, CancellationToken ct);
}
