using FluentValidation;

namespace ParcelFlow.Application.Features.Orders;

public sealed class UpdateOrderItemCommandValidator : AbstractValidator<UpdateOrderItemCommand>
{
    public UpdateOrderItemCommandValidator()
    {
        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Ilość musi być większa od zera.")
            .LessThanOrEqualTo(10_000)
            .WithMessage("Ilość może wynosić co najwyżej 10000.");
    }
}