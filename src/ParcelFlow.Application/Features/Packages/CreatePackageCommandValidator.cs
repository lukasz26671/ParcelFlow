using FluentValidation;

namespace ParcelFlow.Application.Features.Packages;

public sealed class CreatePackageCommandValidator : AbstractValidator<CreatePackageCommand>
{
    public CreatePackageCommandValidator()
    {
        RuleFor(x => x.PackageNumber)
            .MaximumLength(32)
            .WithMessage("Numer paczki może mieć co najwyżej 32 znaki.")
            .Matches(@"^[A-Za-z0-9\-]+$")
            .WithMessage("Numer paczki może zawierać tylko litery, cyfry i myślniki.")
            .When(x => !string.IsNullOrWhiteSpace(x.PackageNumber));

        RuleFor(x => x.OrderId).NotEmpty().WithMessage("Zamówienie jest wymagane.");
        RuleFor(x => x.PackageTypeId).NotEmpty().WithMessage("Typ paczki jest wymagany.");
        RuleFor(x => x.PackingStationId).NotEmpty().WithMessage("Stanowisko pakowania jest wymagane.");
        RuleFor(x => x.PackedByEmployeeId).NotEmpty().WithMessage("Pracownik pakujący jest wymagany.");

        RuleFor(x => x.WeightKg)
            .GreaterThan(0)
            .When(x => x.WeightKg.HasValue)
            .WithMessage("Waga musi być większa od zera.")
            .LessThanOrEqualTo(1_000)
            .When(x => x.WeightKg.HasValue)
            .WithMessage("Waga może wynosić co najwyżej 1000 kg.");

        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("Wymagana jest co najmniej jedna pozycja paczki.")
            .Must(items => items.Select(i => i.OrderItemId).Distinct().Count() == items.Count)
            .WithMessage("Każda pozycja zamówienia może wystąpić tylko raz w paczce.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.OrderItemId)
                .NotEmpty()
                .WithMessage("Pozycja zamówienia jest wymagana.");

            item.RuleFor(i => i.Quantity)
                .GreaterThan(0)
                .WithMessage("Ilość musi być większa od zera.")
                .LessThanOrEqualTo(10_000)
                .WithMessage("Ilość może wynosić co najwyżej 10000.");
        });
    }
}
