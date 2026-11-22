using FluentValidation;

namespace ParcelFlow.Application.Features.Products;

public sealed class CreateProductCategoryCommandValidator : AbstractValidator<CreateProductCategoryCommand>
{
    public CreateProductCategoryCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .WithMessage("Category code is required.")
            .MaximumLength(32)
            .WithMessage("Category code must be at most 32 characters.")
            .Matches(@"^[A-Za-z0-9\-]+$")
            .WithMessage("Category code may contain only letters, digits, and hyphens.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Category name is required.")
            .MaximumLength(128)
            .WithMessage("Category name must be at most 128 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(512)
            .When(x => x.Description is not null);
    }
}
