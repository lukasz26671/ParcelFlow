using FluentValidation;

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
    }
}