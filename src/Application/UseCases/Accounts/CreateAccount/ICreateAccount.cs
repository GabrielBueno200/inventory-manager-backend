using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.CrossCutting.Outputs;

namespace InventoryManager.Application.UseCases.Accounts.CreateAccount;

public interface ICreateAccount
{
    Task<Result<AccountOutput>> ExecuteAsync(CreateAccountInput input, CancellationToken ct);
}
