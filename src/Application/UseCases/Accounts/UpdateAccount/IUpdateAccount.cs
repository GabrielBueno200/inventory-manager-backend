using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.CrossCutting.Outputs;

namespace InventoryManager.Application.UseCases.Accounts.UpdateAccount;

public interface IUpdateAccount
{
    Task<Result<AccountOutput>> ExecuteAsync(UpdateAccountInput input, CancellationToken ct);
}
