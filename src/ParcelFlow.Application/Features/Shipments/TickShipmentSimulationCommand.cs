using ParcelFlow.Application.Common.Cqrs;

namespace ParcelFlow.Application.Features.Shipments;

public sealed record TickShipmentSimulationCommand(string? LeaseOwner = null)
    : ICommand<ShipmentSimulationStatusDto>;
