namespace ParcelFlow.Domain.Entities.Shipments;

public sealed record ShipmentTransitionOutcome(
    ShipmentStatus Status,
    DateTimeOffset? ShippedAtUtc,
    DateTimeOffset? DeliveredAtUtc,
    ShipmentEventType EventType,
    bool OpenCarrierDelayException);
