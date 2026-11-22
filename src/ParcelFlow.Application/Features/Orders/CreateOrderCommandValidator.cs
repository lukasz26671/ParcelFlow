using FluentValidation;

namespace ParcelFlow.Application.Features.Orders;

public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty()
            .WithMessage("Customer is required.");

        RuleFor(x => x.OrderNumber)
            .MaximumLength(32)
            .WithMessage("Order number must be at most 32 characters.")
            .Matches(@"^[A-Za-z0-9\-]+$")
            .WithMessage("Order number may contain only letters, digits, and hyphens.")
            .When(x => !string.IsNullOrWhiteSpace(x.OrderNumber));

        RuleFor(x => x.Notes)
            .MaximumLength(1024)
            .When(x => x.Notes is not null)
            .WithMessage("Notes must be at most 1024 characters.");

        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("At least one order item is required.")
            .Must(items => items.Select(i => i.ProductId).Distinct().Count() == items.Count)
            .WithMessage("Each product may appear only once per order.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId)
                .NotEmpty()
                .WithMessage("Product is required.");

            item.RuleFor(i => i.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than zero.")
                .LessThanOrEqualTo(10_000)
                .WithMessage("Quantity must be at most 10000.");
        });
    }
}
