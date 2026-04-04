using InventoryManager.CrossCutting.Abstractions;

namespace InventoryManager.Application.UseCases.Accounts.DeleteAccount;

public interface IDeleteAccount
{
    Task<Result<bool>> ExecuteAsync(string id, CancellationToken ct);
}
