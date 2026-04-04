using FluentValidation;

namespace InventoryManager.Application.UseCases.Accounts.CreateAccount;

public sealed class CreateAccountValidator : AbstractValidator<CreateAccountInput>
{
    public CreateAccountValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(CreateAccountConstants.NameRequired)
            .MaximumLength(100).WithMessage(CreateAccountConstants.NameTooLong);
    }
}
