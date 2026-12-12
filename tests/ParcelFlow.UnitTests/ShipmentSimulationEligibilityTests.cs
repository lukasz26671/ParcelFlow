using ParcelFlow.Domain.Entities.Shipments.Simulation;

namespace ParcelFlow.UnitTests;

public sealed class ShipmentSimulationEligibilityTests
{
    private static readonly DateTimeOffset Created = DateTimeOffset.Parse("2026-11-21T03:28:00Z");
    private static readonly DateTimeOffset BeforeCreated = DateTimeOffset.Parse("2026-11-17T13:00:00Z");

    [Fact]
    public void ExistsAtVirtualTime_rejects_days_before_created_event()
    {
        Assert.False(ShipmentSimulationEligibility.ExistsAtVirtualTime(
            BeforeCreated,
            shipmentCreatedAtUtc: Created,
            createdEventOccurredAtUtc: [Created]));

        Assert.True(ShipmentSimulationEligibility.ExistsAtVirtualTime(
            Created,
            shipmentCreatedAtUtc: Created,
            createdEventOccurredAtUtc: [Created]));
    }
}
