using FluentValidation;

namespace ParcelFlow.Application.Features.Products;

public sealed class CreateProductCategoryCommandValidator : AbstractValidator<CreateProductCategoryCommand>
{
    public CreateProductCategoryCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .WithMessage("Kod kategorii jest wymagany.")
            .MaximumLength(32)
            .WithMessage("Kod kategorii może mieć co najwyżej 32 znaki.")
            .Matches(@"^[A-Za-z0-9\-]+$")
            .WithMessage("Kod kategorii może zawierać tylko litery, cyfry i myślniki.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Nazwa kategorii jest wymagana.")
            .MaximumLength(128)
            .WithMessage("Nazwa kategorii może mieć co najwyżej 128 znaków.");

        RuleFor(x => x.Description)
            .MaximumLength(512)
            .When(x => x.Description is not null);
    }
}
