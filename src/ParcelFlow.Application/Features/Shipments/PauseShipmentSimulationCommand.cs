using ParcelFlow.Application.Common.Cqrs;

namespace ParcelFlow.Application.Features.Shipments;

public sealed record PauseShipmentSimulationCommand : ICommand<ShipmentSimulationStatusDto>;
