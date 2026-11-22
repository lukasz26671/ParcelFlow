using FluentValidation;

namespace ParcelFlow.Application.Features.Products;

public sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Sku)
            .NotEmpty()
            .WithMessage("SKU is required.")
            .MaximumLength(64)
            .WithMessage("SKU must be at most 64 characters.")
            .Matches(@"^[A-Za-z0-9\-]+$")
            .WithMessage("SKU may contain only letters, digits, and hyphens.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required.")
            .MaximumLength(200)
            .WithMessage("Name must be at most 200 characters.");

        RuleFor(x => x.ProductCategoryId)
            .NotEmpty()
            .WithMessage("Category is required.");

        RuleFor(x => x.UnitPrice)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Unit price must be zero or greater.")
            .LessThanOrEqualTo(1_000_000)
            .WithMessage("Unit price must be at most 1000000.");

        RuleFor(x => x.WeightKg)
            .GreaterThan(0)
            .WithMessage("Weight must be greater than zero.")
            .LessThanOrEqualTo(1_000)
            .WithMessage("Weight must be at most 1000 kg.");
    }
}
