namespace InventoryManager.Application.UseCases.Movements.RegisterEntry;

using FluentValidation;

public sealed class RegisterEntryValidator : AbstractValidator<RegisterEntryInput>
{
    public RegisterEntryValidator()
    {
        RuleFor(x => x.Quantity)
            .GreaterThanOrEqualTo(1).WithMessage(RegisterEntryConstants.QuantityInvalid);

        RuleFor(x => x.Notes)
            .MaximumLength(200).WithMessage(RegisterEntryConstants.NotesTooLong)
            .When(x => x.Notes is not null);
    }
}
