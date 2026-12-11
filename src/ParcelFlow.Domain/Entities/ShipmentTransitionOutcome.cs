namespace ParcelFlow.Domain.Entities;

/// <summary>
/// Pure result of evaluating a shipment transition. Side effects (EF, audit, SignalR)
/// are applied by handlers after accepting this outcome.
/// </summary>
public sealed record ShipmentTransitionOutcome(
    ShipmentStatus Status,
    DateTimeOffset? ShippedAtUtc,
    DateTimeOffset? DeliveredAtUtc,
    ShipmentEventType EventType,
    bool OpenCarrierDelayException);
