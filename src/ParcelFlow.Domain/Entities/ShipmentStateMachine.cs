using ParcelFlow.Domain.Common;

namespace ParcelFlow.Domain.Entities;

/// <summary>
/// Deterministic turn-style shipment transitions: (status, action, virtual time) → outcome or error.
/// </summary>
public static class ShipmentStateMachine
{
    public static Result<ShipmentTransitionOutcome> Evaluate(
        ShipmentStatus currentStatus,
        ShipmentTransitionAction action,
        DateTimeOffset virtualTimeUtc,
        DateTimeOffset? currentShippedAtUtc,
        DateTimeOffset? currentDeliveredAtUtc)
    {
        return (currentStatus, action) switch
        {
            (ShipmentStatus.Created, ShipmentTransitionAction.HandOver) =>
                new ShipmentTransitionOutcome(
                    ShipmentStatus.HandedOver,
                    currentShippedAtUtc ?? virtualTimeUtc,
                    currentDeliveredAtUtc,
                    ShipmentEventType.HandedOver,
                    OpenCarrierDelayException: false),

            (ShipmentStatus.HandedOver, ShipmentTransitionAction.StartTransit) =>
                new ShipmentTransitionOutcome(
                    ShipmentStatus.InTransit,
                    currentShippedAtUtc ?? virtualTimeUtc,
                    currentDeliveredAtUtc,
                    ShipmentEventType.InTransit,
                    OpenCarrierDelayException: false),

            (ShipmentStatus.InTransit, ShipmentTransitionAction.Deliver) =>
                new ShipmentTransitionOutcome(
                    ShipmentStatus.Delivered,
                    currentShippedAtUtc,
                    virtualTimeUtc,
                    ShipmentEventType.Delivered,
                    OpenCarrierDelayException: false),

            (ShipmentStatus.InTransit, ShipmentTransitionAction.Return) =>
                new ShipmentTransitionOutcome(
                    ShipmentStatus.Returned,
                    currentShippedAtUtc,
                    virtualTimeUtc,
                    ShipmentEventType.Returned,
                    OpenCarrierDelayException: false),

            (ShipmentStatus.InTransit, ShipmentTransitionAction.RecordTransportProblem) =>
                new ShipmentTransitionOutcome(
                    ShipmentStatus.InTransit,
                    currentShippedAtUtc,
                    currentDeliveredAtUtc,
                    ShipmentEventType.Exception,
                    OpenCarrierDelayException: true),

            _ => Error.BusinessRule(
                TransitionBlockedReason(currentStatus, action),
                ErrorCodes.ShipmentTransitionNotAllowed),
        };
    }

    public static string TransitionBlockedReason(
        ShipmentStatus status,
        ShipmentTransitionAction action) =>
        $"Przejście '{action}' nie jest dozwolone ze statusu '{status}'.";
}
