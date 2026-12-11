using FluentValidation;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Shipments.Simulation;

namespace ParcelFlow.Application.Features.Shipments;

public sealed class StartShipmentSimulationCommandValidator : AbstractValidator<StartShipmentSimulationCommand>
{
    public StartShipmentSimulationCommandValidator()
    {
        RuleFor(x => x.SpeedMultiplier)
            .InclusiveBetween(0.25d, 64d)
            .WithMessage("Prędkość musi być w zakresie 0,25–64.");

        RuleFor(x => x.MaxShipmentsPerTick)
            .InclusiveBetween(1, 500)
            .WithMessage("Limit wysyłek na tick musi być w zakresie 1–500.");

        RuleFor(x => x)
            .Must(x => x.Mode != ShipmentSimulationMode.Historical ||
                       (x.RangeFromUtc is not null && x.RangeToUtc is not null))
            .WithMessage("Zakres historyczny wymaga dat Od i Do.")
            .OverridePropertyName("rangeFromUtc");

        RuleFor(x => x)
            .Must(x => x.Mode != ShipmentSimulationMode.Historical ||
                       x.RangeFromUtc is null ||
                       x.RangeToUtc is null ||
                       x.RangeFromUtc.Value.Date <= x.RangeToUtc.Value.Date)
            .WithMessage("Data Od nie może być późniejsza niż Do.")
            .OverridePropertyName("rangeToUtc");
    }
}
