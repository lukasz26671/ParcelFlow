using FluentValidation;
using ParcelFlow.Application.Common.Validation;

namespace ParcelFlow.Application.Features.Customers;

public sealed class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
{
    public UpdateCustomerCommandValidator()
    {
        RuleFor(x => x.Code)
            .MaximumLength(32)
            .WithMessage("Kod klienta może mieć co najwyżej 32 znaki.")
            .Matches(@"^[A-Za-z0-9\-]+$")
            .WithMessage("Kod klienta może zawierać tylko litery, cyfry i myślniki.")
            .When(x => !string.IsNullOrWhiteSpace(x.Code));

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Nazwa klienta jest wymagana.")
            .MaximumLength(200)
            .WithMessage("Nazwa klienta może mieć co najwyżej 200 znaków.");

        RuleFor(x => x.Email)
            .MaximumLength(256)
            .WithMessage("E-mail może mieć co najwyżej 256 znaków.")
            .EmailAddress()
            .WithMessage("Format e-maila jest nieprawidłowy.")
            .When(x => !string.IsNullOrWhiteSpace(x.Email));

        RuleFor(x => x.Phone)
            .MaximumLength(64)
            .Must((command, phone) => PhoneNumberNormalizer.TryNormalize(phone, command.Country, out _))
            .When(x => !string.IsNullOrWhiteSpace(x.Phone))
            .WithMessage("Numer telefonu jest nieprawidłowy.");
        RuleFor(x => x.AddressLine1).MaximumLength(256).When(x => x.AddressLine1 is not null);
        RuleFor(x => x.City).MaximumLength(128).When(x => x.City is not null);
        RuleFor(x => x.PostalCode).MaximumLength(32).When(x => x.PostalCode is not null);
        RuleFor(x => x.Country).MaximumLength(64).When(x => x.Country is not null);
        RuleFor(x => x.Nip)
            .Must(value => PolishNipValidator.TryNormalize(value, out _))
            .WithMessage("NIP musi składać się z 10 cyfr i mieć prawidłową sumę kontrolną.");
        RuleFor(x => x.ContactPerson)
            .MaximumLength(200)
            .WithMessage("Osoba kontaktowa może mieć co najwyżej 200 znaków.");
    }
}