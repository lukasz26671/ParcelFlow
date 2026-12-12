namespace ParcelFlow.Domain.Entities.Shipments.Simulation;

/// <summary>
/// Historical simulation may run a virtual calendar before a shipment exists.
/// Events must never be stamped earlier than the shipment's Created moment.
/// </summary>
public static class ShipmentSimulationEligibility
{
    public static DateTimeOffset? ResolveCreatedAtUtc(
        DateTimeOffset? shipmentCreatedAtUtc,
        IEnumerable<DateTimeOffset> createdEventOccurredAtUtc)
    {
        DateTimeOffset? fromEvents = null;
        foreach (var occurredAt in createdEventOccurredAtUtc)
        {
            if (fromEvents is null || occurredAt < fromEvents)
            {
                fromEvents = occurredAt;
            }
        }

        if (fromEvents is { } eventAt && shipmentCreatedAtUtc is { } auditAt)
        {
            return eventAt < auditAt ? eventAt : auditAt;
        }

        return fromEvents ?? shipmentCreatedAtUtc;
    }

    public static bool ExistsAtVirtualTime(
        DateTimeOffset virtualTimeUtc,
        DateTimeOffset? shipmentCreatedAtUtc,
        IEnumerable<DateTimeOffset> createdEventOccurredAtUtc)
    {
        var createdAt = ResolveCreatedAtUtc(shipmentCreatedAtUtc, createdEventOccurredAtUtc);
        return createdAt is null || virtualTimeUtc >= createdAt;
    }
}
