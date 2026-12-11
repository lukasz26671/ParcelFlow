using FluentValidation;

namespace ParcelFlow.Application.Features.Exceptions;

public sealed class CreateExceptionCaseCommandValidator : AbstractValidator<CreateExceptionCaseCommand>
{
    public CreateExceptionCaseCommandValidator()
    {
        RuleFor(x => x.CaseNumber)
            .MaximumLength(32)
            .WithMessage("Numer sprawy może mieć co najwyżej 32 znaki.")
            .Matches(@"^[A-Za-z0-9\-]+$")
            .WithMessage("Numer sprawy może zawierać tylko litery, cyfry i myślniki.")
            .When(x => !string.IsNullOrWhiteSpace(x.CaseNumber));

        RuleFor(x => x.ExceptionReasonCodeId)
            .NotEmpty()
            .WithMessage("Powód wyjątku jest wymagany.");

        RuleFor(x => x.Notes)
            .MaximumLength(1024)
            .WithMessage("Notatki mogą mieć co najwyżej 1024 znaki.")
            .When(x => !string.IsNullOrWhiteSpace(x.Notes));

        RuleFor(x => x)
            .Must(x => x.PackageId.HasValue || x.ShipmentId.HasValue)
            .WithMessage("Powiąż co najmniej paczkę lub wysyłkę.")
            .WithName("packageId");
    }
}
