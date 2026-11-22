using FluentValidation;

namespace ParcelFlow.Application.Features.Customers;

public sealed class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerCommandValidator()
    {
        RuleFor(x => x.Code)
            .MaximumLength(32)
            .WithMessage("Customer code must be at most 32 characters.")
            .Matches(@"^[A-Za-z0-9\-]+$")
            .WithMessage("Customer code may contain only letters, digits, and hyphens.")
            .When(x => !string.IsNullOrWhiteSpace(x.Code));

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Customer name is required.")
            .MaximumLength(200)
            .WithMessage("Customer name must be at most 200 characters.");

        RuleFor(x => x.Email)
            .MaximumLength(256)
            .When(x => x.Email is not null)
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.Email))
            .WithMessage("Email format is invalid.");

        RuleFor(x => x.Phone).MaximumLength(64).When(x => x.Phone is not null);
        RuleFor(x => x.AddressLine1).MaximumLength(256).When(x => x.AddressLine1 is not null);
        RuleFor(x => x.City).MaximumLength(128).When(x => x.City is not null);
        RuleFor(x => x.PostalCode).MaximumLength(32).When(x => x.PostalCode is not null);
        RuleFor(x => x.Country).MaximumLength(64).When(x => x.Country is not null);
    }
}
