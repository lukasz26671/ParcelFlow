using FluentValidation;
using ParcelFlow.Domain.Entities.Orders;

namespace ParcelFlow.Application.Features.Orders;

public sealed class AddOrderItemCommandValidator : AbstractValidator<AddOrderItemCommand>
{
    public AddOrderItemCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty().WithMessage("Produkt jest wymagany.");
        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Ilość musi być większa od zera.")
            .LessThanOrEqualTo(10_000)
            .WithMessage("Ilość może wynosić co najwyżej 10000.");

        RuleFor(x => x.DiscountValue)
            .Must((command, value) => DiscountCalculator.IsValid(command.DiscountType, value))
            .WithMessage("Rabat pozycji musi być nieujemną kwotą lub procentem od 1 do 100 (jedno miejsce po przecinku).");
    }
}