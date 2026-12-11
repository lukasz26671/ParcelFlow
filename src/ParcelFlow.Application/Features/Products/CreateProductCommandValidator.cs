using FluentValidation;

namespace ParcelFlow.Application.Features.Products;

public sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Sku)
            .NotEmpty()
            .WithMessage("SKU jest wymagane.")
            .MaximumLength(64)
            .WithMessage("SKU może mieć co najwyżej 64 znaki.")
            .Matches(@"^[A-Za-z0-9\-]+$")
            .WithMessage("SKU może zawierać tylko litery, cyfry i myślniki.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Nazwa jest wymagana.")
            .MaximumLength(200)
            .WithMessage("Nazwa może mieć co najwyżej 200 znaków.");

        RuleFor(x => x.ProductCategoryId)
            .NotEmpty()
            .WithMessage("Kategoria jest wymagana.");

        RuleFor(x => x.UnitPrice)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Cena jednostkowa musi być większa lub równa zero.")
            .LessThanOrEqualTo(1_000_000)
            .WithMessage("Cena jednostkowa może wynosić co najwyżej 1000000.");

        RuleFor(x => x.WeightKg)
            .GreaterThan(0)
            .WithMessage("Waga musi być większa od zera.")
            .LessThanOrEqualTo(1_000)
            .WithMessage("Waga może wynosić co najwyżej 1000 kg.");
    }
}
