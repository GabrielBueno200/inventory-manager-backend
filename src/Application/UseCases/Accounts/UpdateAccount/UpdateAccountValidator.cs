namespace InventoryManager.Application.UseCases.Accounts.UpdateAccount;

using FluentValidation;

public sealed class UpdateAccountValidator : AbstractValidator<UpdateAccountInput>
{
    public UpdateAccountValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(UpdateAccountConstants.NameRequired)
            .MaximumLength(100).WithMessage(UpdateAccountConstants.NameTooLong);
    }
}
