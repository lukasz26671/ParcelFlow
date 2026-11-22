using FluentValidation;

namespace ParcelFlow.Application.Features.Exceptions;

public sealed class CreateExceptionCaseCommandValidator : AbstractValidator<CreateExceptionCaseCommand>
{
    public CreateExceptionCaseCommandValidator()
    {
        RuleFor(x => x.CaseNumber)
            .MaximumLength(32)
            .WithMessage("Case number must be at most 32 characters.")
            .Matches(@"^[A-Za-z0-9\-]+$")
            .WithMessage("Case number may contain only letters, digits, and hyphens.")
            .When(x => !string.IsNullOrWhiteSpace(x.CaseNumber));

        RuleFor(x => x.Reason)
            .NotEmpty()
            .WithMessage("Reason is required.")
            .MaximumLength(512)
            .WithMessage("Reason must be at most 512 characters.");

        RuleFor(x => x)
            .Must(x => x.PackageId.HasValue || x.ShipmentId.HasValue)
            .WithMessage("Link at least a package or a shipment.")
            .WithName("packageId");
    }
}
