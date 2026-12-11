using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Shipments;

namespace ParcelFlow.UnitTests;

public sealed class ShipmentStateMachineTests
{
    private static readonly DateTimeOffset T0 = DateTimeOffset.Parse("2026-03-01T12:00:00Z");
    private static readonly DateTimeOffset T1 = DateTimeOffset.Parse("2026-03-02T12:00:00Z");

    [Fact]
    public void Happy_path_delivery_sets_timestamps()
    {
        var shipment = Shipment.Create("TRK-1", PackageId.New(), CarrierId.New(), null);

        Assert.True(shipment.HandOver(T0) is ShipmentTransitionOutcome);
        Assert.Equal(ShipmentStatus.HandedOver, shipment.Status);
        Assert.Equal(T0, shipment.ShippedAtUtc);

        Assert.True(shipment.StartTransit(T0) is ShipmentTransitionOutcome);
        Assert.Equal(ShipmentStatus.InTransit, shipment.Status);

        Assert.True(shipment.Deliver(T1) is ShipmentTransitionOutcome);
        Assert.Equal(ShipmentStatus.Delivered, shipment.Status);
        Assert.Equal(T1, shipment.DeliveredAtUtc);
    }

    [Fact]
    public void Return_path_from_in_transit()
    {
        var shipment = Shipment.Create("TRK-2", PackageId.New(), CarrierId.New(), null);
        Assert.True(shipment.HandOver(T0) is ShipmentTransitionOutcome);
        Assert.True(shipment.StartTransit(T0) is ShipmentTransitionOutcome);
        Assert.True(shipment.Return(T1) is ShipmentTransitionOutcome);
        Assert.Equal(ShipmentStatus.Returned, shipment.Status);
        Assert.Equal(T1, shipment.DeliveredAtUtc);
    }

    [Fact]
    public void Transport_problem_keeps_in_transit_and_flags_exception()
    {
        var shipment = Shipment.Create("TRK-3", PackageId.New(), CarrierId.New(), null);
        Assert.True(shipment.HandOver(T0) is ShipmentTransitionOutcome);
        Assert.True(shipment.StartTransit(T0) is ShipmentTransitionOutcome);

        var result = shipment.RecordTransportProblem(T1);
        Assert.True(result is ShipmentTransitionOutcome outcome &&
                    outcome.OpenCarrierDelayException &&
                    outcome.EventType == ShipmentEventType.Exception);
        Assert.Equal(ShipmentStatus.InTransit, shipment.Status);
        Assert.Null(shipment.DeliveredAtUtc);
    }

    [Theory]
    [InlineData(ShipmentStatus.Created, ShipmentTransitionAction.Deliver)]
    [InlineData(ShipmentStatus.Created, ShipmentTransitionAction.StartTransit)]
    [InlineData(ShipmentStatus.HandedOver, ShipmentTransitionAction.Deliver)]
    [InlineData(ShipmentStatus.Delivered, ShipmentTransitionAction.HandOver)]
    [InlineData(ShipmentStatus.Returned, ShipmentTransitionAction.Return)]
    public void Invalid_transitions_are_rejected(ShipmentStatus status, ShipmentTransitionAction action)
    {
        var evaluated = ShipmentStateMachine.Evaluate(status, action, T0, null, null);
        Assert.True(evaluated is Error error && error.Code == ErrorCodes.ShipmentTransitionNotAllowed);
    }

    [Fact]
    public void Evaluate_is_deterministic_for_same_inputs()
    {
        var a = ShipmentStateMachine.Evaluate(
            ShipmentStatus.InTransit,
            ShipmentTransitionAction.Deliver,
            T1,
            T0,
            null);
        var b = ShipmentStateMachine.Evaluate(
            ShipmentStatus.InTransit,
            ShipmentTransitionAction.Deliver,
            T1,
            T0,
            null);

        if (a is not ShipmentTransitionOutcome left || b is not ShipmentTransitionOutcome right)
        {
            Assert.Fail("Oczekiwano dwóch identycznych wyników przejścia.");
            return;
        }

        Assert.Equal(left, right);
    }
}
