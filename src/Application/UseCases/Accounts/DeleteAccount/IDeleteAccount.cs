using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.CrossCutting.Outputs;

namespace InventoryManager.Application.UseCases.Accounts.DeleteAccount;

public interface IDeleteAccount
{
    Task<Result<bool>> ExecuteAsync(string id, CancellationToken ct);
}
