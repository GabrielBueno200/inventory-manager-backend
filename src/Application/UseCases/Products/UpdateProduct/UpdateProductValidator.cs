namespace InventoryManager.Application.UseCases.Products.UpdateProduct;

using FluentValidation;

public sealed class UpdateProductValidator : AbstractValidator<UpdateProductInput>
{
    public UpdateProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(UpdateProductConstants.NameRequired)
            .MaximumLength(100).WithMessage(UpdateProductConstants.NameTooLong);

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage(UpdateProductConstants.DescriptionTooLong)
            .When(x => x.Description is not null);

        RuleFor(x => x.AccountIds)
            .NotEmpty().WithMessage(UpdateProductConstants.AccountIdsRequired);
    }
}
