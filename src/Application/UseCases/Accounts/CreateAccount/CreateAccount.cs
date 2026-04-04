using FluentValidation;
using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.Domain.Entities;
using InventoryManager.Domain.Interfaces;

namespace InventoryManager.Application.UseCases.Accounts.CreateAccount;

public sealed class CreateAccount(IAccountRepository repository, IValidator<CreateAccountInput> validator) : ICreateAccount
{
    public async Task<Result<AccountOutput>> ExecuteAsync(CreateAccountInput input, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(input, ct);
        if (!validation.IsValid)
        {
            return Result<AccountOutput>.ValidationError(validation.Errors[0].ErrorMessage);
        }

        var account = Account.Create(input.Name);
        var created = await repository.AddAsync(account, ct);
        return Result<AccountOutput>.Success(AccountMapper.ToOutput(created));
    }
}
