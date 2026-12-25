using FluentValidation;
using ParcelFlow.Application.Common.Validation;
using ParcelFlow.Domain.Entities.Orders;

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

        RuleFor(x => x.Priority)
            .IsInEnum()
            .WithMessage("Priorytet zamówienia jest nieprawidłowy.");

        RuleFor(x => x.SaleType)
            .IsInEnum()
            .WithMessage("Sposób sprzedaży jest nieprawidłowy.");

        RuleFor(x => x.RecipientName).MaximumLength(200);
        RuleFor(x => x.RecipientPhone)
            .MaximumLength(64)
            .Must((command, phone) => PhoneNumberNormalizer.TryNormalize(phone, command.DeliveryCountry, out _))
            .When(x => !string.IsNullOrWhiteSpace(x.RecipientPhone))
            .WithMessage("Numer telefonu odbiorcy jest nieprawidłowy.");
        RuleFor(x => x.DeliveryAddressLine1).MaximumLength(520);
        RuleFor(x => x.DeliveryCity).MaximumLength(128);
        RuleFor(x => x.DeliveryPostalCode).MaximumLength(32);
        RuleFor(x => x.DeliveryCountry).MaximumLength(64);
        RuleFor(x => x.DiscountValue)
            .Must((command, value) => DiscountCalculator.IsValid(command.DiscountType, value))
            .WithMessage("Rabat zamówienia musi być nieujemną kwotą lub procentem od 1 do 100 (jedno miejsce po przecinku).");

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

            item.RuleFor(i => i.DiscountValue)
                .Must((line, value) => DiscountCalculator.IsValid(line.DiscountType, value))
                .WithMessage("Rabat pozycji musi być nieujemną kwotą lub procentem od 1 do 100 (jedno miejsce po przecinku).");
        });
    }
}
