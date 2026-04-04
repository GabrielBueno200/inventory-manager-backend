
using System.Text.RegularExpressions;
using FluentValidation;

namespace InventoryManager.Application.UseCases.Parameters.UpdateParameter;

public sealed class UpdateParameterValidator : AbstractValidator<UpdateParameterInput>
{
    private static readonly Regex HexColorRegex = new(@"^#[0-9a-fA-F]{6}$", RegexOptions.Compiled);

    public UpdateParameterValidator()
    {
        RuleFor(x => x.Value)
            .GreaterThanOrEqualTo(0).WithMessage(UpdateParameterConstants.ValueInvalid)
            .When(x => x.Value.HasValue);

        RuleFor(x => x.Color)
            .Must(c => c is null || HexColorRegex.IsMatch(c)).WithMessage(UpdateParameterConstants.ColorInvalid);
    }
}
