namespace InventoryManager.Application.UseCases.Accounts.CreateAccount;

using FluentValidation;

public sealed class CreateAccountValidator : AbstractValidator<CreateAccountInput>
{
    public CreateAccountValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(CreateAccountConstants.NameRequired)
            .MaximumLength(100).WithMessage(CreateAccountConstants.NameTooLong);
    }
}
