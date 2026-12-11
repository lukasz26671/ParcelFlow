using FluentValidation;

namespace ParcelFlow.Application.Features.Orders;

public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty()
            .WithMessage("Klient jest wymagany.");

        RuleFor(x => x.OrderNumber)
            .MaximumLength(32)
            .WithMessage("Numer zamówienia może mieć co najwyżej 32 znaki.")
            .Matches(@"^[A-Za-z0-9\-]+$")
            .WithMessage("Numer zamówienia może zawierać tylko litery, cyfry i myślniki.")
            .When(x => !string.IsNullOrWhiteSpace(x.OrderNumber));

        RuleFor(x => x.Notes)
            .MaximumLength(1024)
            .When(x => x.Notes is not null)
            .WithMessage("Notatki mogą mieć co najwyżej 1024 znaki.");

        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("Wymagana jest co najmniej jedna pozycja zamówienia.")
            .Must(items => items.Select(i => i.ProductId).Distinct().Count() == items.Count)
            .WithMessage("Każdy produkt może wystąpić tylko raz w zamówieniu.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId)
                .NotEmpty()
                .WithMessage("Produkt jest wymagany.");

            item.RuleFor(i => i.Quantity)
                .GreaterThan(0)
                .WithMessage("Ilość musi być większa od zera.")
                .LessThanOrEqualTo(10_000)
                .WithMessage("Ilość może wynosić co najwyżej 10000.");
        });
    }
}
