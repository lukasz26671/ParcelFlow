using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Shipments;

public sealed record StartShipmentSimulationCommand(
    ShipmentSimulationMode Mode,
    DateTimeOffset? RangeFromUtc,
    DateTimeOffset? RangeToUtc,
    long? Seed,
    double SpeedMultiplier,
    int MaxShipmentsPerTick) : ICommand<ShipmentSimulationStatusDto>;
