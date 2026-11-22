using FluentValidation;

namespace ParcelFlow.Application.Features.Smoke;

public sealed class PingCommandValidator : AbstractValidator<PingCommand>
{
    public PingCommandValidator()
    {
        RuleFor(command => command.Message)
            .NotEmpty()
            .MaximumLength(32);
    }
}
