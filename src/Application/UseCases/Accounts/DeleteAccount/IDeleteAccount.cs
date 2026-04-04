namespace InventoryManager.Application.UseCases.Accounts.DeleteAccount;

using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;

public interface IDeleteAccount
{
    Task<Result<bool>> ExecuteAsync(string id, CancellationToken ct);
}
