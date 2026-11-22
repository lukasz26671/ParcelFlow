using FluentValidation;

namespace ParcelFlow.Application.Features.Shipments;

public sealed class CreateShipmentCommandValidator : AbstractValidator<CreateShipmentCommand>
{
    public CreateShipmentCommandValidator()
    {
        RuleFor(x => x.TrackingNumber)
            .MaximumLength(64)
            .WithMessage("Tracking number must be at most 64 characters.")
            .Matches(@"^[A-Za-z0-9\-]+$")
            .WithMessage("Tracking number may contain only letters, digits, and hyphens.")
            .When(x => !string.IsNullOrWhiteSpace(x.TrackingNumber));

        RuleFor(x => x.PackageId).NotEmpty().WithMessage("Package is required.");
        RuleFor(x => x.CarrierId).NotEmpty().WithMessage("Carrier is required.");

        RuleFor(x => x.EventNotes)
            .MaximumLength(512)
            .When(x => x.EventNotes is not null)
            .WithMessage("Event notes must be at most 512 characters.");
    }
}
