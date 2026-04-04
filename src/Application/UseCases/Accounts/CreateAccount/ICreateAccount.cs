using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;

namespace InventoryManager.Application.UseCases.Accounts.CreateAccount;

public interface ICreateAccount
{
    Task<Result<AccountOutput>> ExecuteAsync(CreateAccountInput input, CancellationToken ct);
}
