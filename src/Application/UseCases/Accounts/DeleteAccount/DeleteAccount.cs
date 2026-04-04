namespace InventoryManager.Application.UseCases.Accounts.DeleteAccount;

using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Domain.Interfaces;
using InventoryManager.CrossCutting.Abstractions;

public sealed class DeleteAccount(IAccountRepository repository) : IDeleteAccount
{
    public async Task<Result<bool>> ExecuteAsync(string id, CancellationToken ct)
    {
        var account = await repository.GetByIdAsync(id, ct);
        if (account is null)
            return Result<bool>.NotFound(DeleteAccountConstants.NotFound);

        await repository.DeleteAsync(id, ct);
        return Result<bool>.Success(true);
    }
}
