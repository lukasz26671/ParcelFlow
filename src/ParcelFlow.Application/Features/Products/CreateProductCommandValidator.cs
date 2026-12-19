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

        RuleFor(x => x.ProductCategoryIds)
            .NotNull()
            .WithMessage("Kategorie są wymagane.")
            .Must(ids => ids is { Count: > 0 })
            .WithMessage("Wybierz co najmniej jedną kategorię.")
            .Must(ids => ids is null || ids.Count <= 8)
            .WithMessage("Produkt może mieć co najwyżej 8 kategorii.")
            .Must(ids => ids is null || ids.Distinct().Count() == ids.Count)
            .WithMessage("Kategorie nie mogą się powtarzać.")
            .Must(ids => ids is null || ids.All(id => id.Value != Guid.Empty))
            .WithMessage("Wybrano nieprawidłową kategorię.");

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
