namespace InventoryManager.Application.UseCases.Accounts.CreateAccount;

using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;

public interface ICreateAccount
{
    Task<Result<AccountOutput>> ExecuteAsync(CreateAccountInput input, CancellationToken ct);
}
