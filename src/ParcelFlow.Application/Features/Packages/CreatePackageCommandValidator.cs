using FluentValidation;

namespace ParcelFlow.Application.Features.Packages;

public sealed class CreatePackageCommandValidator : AbstractValidator<CreatePackageCommand>
{
    public CreatePackageCommandValidator()
    {
        RuleFor(x => x.PackageNumber)
            .MaximumLength(32)
            .WithMessage("Package number must be at most 32 characters.")
            .Matches(@"^[A-Za-z0-9\-]+$")
            .WithMessage("Package number may contain only letters, digits, and hyphens.")
            .When(x => !string.IsNullOrWhiteSpace(x.PackageNumber));

        RuleFor(x => x.OrderId).NotEmpty().WithMessage("Order is required.");
        RuleFor(x => x.PackageTypeId).NotEmpty().WithMessage("Package type is required.");
        RuleFor(x => x.PackingStationId).NotEmpty().WithMessage("Packing station is required.");
        RuleFor(x => x.PackedByEmployeeId).NotEmpty().WithMessage("Packing employee is required.");

        RuleFor(x => x.WeightKg)
            .GreaterThan(0)
            .When(x => x.WeightKg.HasValue)
            .WithMessage("Weight must be greater than zero.")
            .LessThanOrEqualTo(1_000)
            .When(x => x.WeightKg.HasValue)
            .WithMessage("Weight must be at most 1000 kg.");

        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("At least one package item is required.")
            .Must(items => items.Select(i => i.OrderItemId).Distinct().Count() == items.Count)
            .WithMessage("Each order item may appear only once per package.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.OrderItemId)
                .NotEmpty()
                .WithMessage("Order item is required.");

            item.RuleFor(i => i.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than zero.")
                .LessThanOrEqualTo(10_000)
                .WithMessage("Quantity must be at most 10000.");
        });
    }
}
