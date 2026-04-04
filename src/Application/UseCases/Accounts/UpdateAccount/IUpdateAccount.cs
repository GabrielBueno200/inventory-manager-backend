using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;

namespace InventoryManager.Application.UseCases.Accounts.UpdateAccount;

public interface IUpdateAccount
{
    Task<Result<AccountOutput>> ExecuteAsync(UpdateAccountInput input, CancellationToken ct);
}
