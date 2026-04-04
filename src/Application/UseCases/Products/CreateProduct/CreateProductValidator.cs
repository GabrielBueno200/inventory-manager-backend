namespace InventoryManager.Application.UseCases.Products.CreateProduct;

using FluentValidation;

public sealed class CreateProductValidator : AbstractValidator<CreateProductInput>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(CreateProductConstants.NameRequired)
            .MaximumLength(100).WithMessage(CreateProductConstants.NameTooLong);

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage(CreateProductConstants.DescriptionTooLong)
            .When(x => x.Description is not null);

        RuleFor(x => x.AccountIds)
            .NotEmpty().WithMessage(CreateProductConstants.AccountIdsRequired);
    }
}
