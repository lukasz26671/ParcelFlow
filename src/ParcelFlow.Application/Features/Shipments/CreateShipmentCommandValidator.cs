using FluentValidation;

namespace ParcelFlow.Application.Features.Shipments;

public sealed class CreateShipmentCommandValidator : AbstractValidator<CreateShipmentCommand>
{
    public CreateShipmentCommandValidator()
    {
        RuleFor(x => x.TrackingNumber)
            .MaximumLength(64)
            .WithMessage("Numer śledzenia może mieć co najwyżej 64 znaki.")
            .Matches(@"^[A-Za-z0-9\-]+$")
            .WithMessage("Numer śledzenia może zawierać tylko litery, cyfry i myślniki.")
            .When(x => !string.IsNullOrWhiteSpace(x.TrackingNumber));

        RuleFor(x => x.PackageId).NotEmpty().WithMessage("Paczka jest wymagana.");
        RuleFor(x => x.CarrierId).NotEmpty().WithMessage("Przewoźnik jest wymagany.");

        RuleFor(x => x.EventNotes)
            .MaximumLength(512)
            .When(x => x.EventNotes is not null)
            .WithMessage("Notatki zdarzenia mogą mieć co najwyżej 512 znaków.");
    }
}
