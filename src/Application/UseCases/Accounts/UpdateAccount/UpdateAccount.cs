using FluentValidation;
using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Domain.Interfaces;
using InventoryManager.CrossCutting.Abstractions;

namespace InventoryManager.Application.UseCases.Accounts.UpdateAccount;

public sealed class UpdateAccount(IAccountRepository repository, IValidator<UpdateAccountInput> validator) : IUpdateAccount
{
    public async Task<Result<AccountOutput>> ExecuteAsync(UpdateAccountInput input, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(input, ct);
        if (!validation.IsValid)
        {
            return Result<AccountOutput>.ValidationError(validation.Errors[0].ErrorMessage);
        }

        var account = await repository.GetByIdAsync(input.Id, ct);
        if (account is null)
        {
            return Result<AccountOutput>.NotFound(UpdateAccountConstants.NotFound);
        }

        account.UpdateName(input.Name);
        var updated = await repository.UpdateAsync(account, ct);
        return Result<AccountOutput>.Success(AccountMapper.ToOutput(updated));
    }
}
