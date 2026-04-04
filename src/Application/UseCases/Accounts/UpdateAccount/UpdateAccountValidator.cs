using FluentValidation;

namespace InventoryManager.Application.UseCases.Accounts.UpdateAccount;

public sealed class UpdateAccountValidator : AbstractValidator<UpdateAccountInput>
{
    public UpdateAccountValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(UpdateAccountConstants.NameRequired)
            .MaximumLength(100).WithMessage(UpdateAccountConstants.NameTooLong);
    }
}
