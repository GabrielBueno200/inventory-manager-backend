using InventoryManager.Domain.Interfaces;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.CrossCutting.Outputs;

namespace InventoryManager.Application.UseCases.Accounts.DeleteAccount;

public sealed class DeleteAccount(IAccountRepository repository) : IDeleteAccount
{
    public async Task<Result<bool>> ExecuteAsync(string id, CancellationToken ct)
    {
        var account = await repository.GetByIdAsync(id, ct);
        if (account is null)
        {
            return Result<bool>.NotFound(DeleteAccountConstants.NotFound);
        }

        await repository.DeleteAsync(id, ct);
        return Result<bool>.Success(true);
    }
}
