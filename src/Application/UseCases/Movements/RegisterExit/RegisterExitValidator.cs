
using FluentValidation;

namespace InventoryManager.Application.UseCases.Movements.RegisterExit;

public sealed class RegisterExitValidator : AbstractValidator<RegisterExitInput>
{
    public RegisterExitValidator()
    {
        RuleFor(x => x.AccountId)
            .NotEmpty().WithMessage(RegisterExitConstants.AccountIdRequired);

        RuleFor(x => x.Quantity)
            .GreaterThanOrEqualTo(1).WithMessage(RegisterExitConstants.QuantityInvalid);

        RuleFor(x => x.Notes)
            .MaximumLength(200).WithMessage(RegisterExitConstants.NotesTooLong)
            .When(x => x.Notes is not null);
    }
}
