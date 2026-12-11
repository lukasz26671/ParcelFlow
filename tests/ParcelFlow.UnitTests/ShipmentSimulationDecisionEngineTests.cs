using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Shipments;
using ParcelFlow.Domain.Entities.Shipments.Simulation;

namespace ParcelFlow.UnitTests;

public sealed class ShipmentSimulationDecisionEngineTests
{
    [Fact]
    public void Same_seed_and_shipment_yield_same_scenario()
    {
        var shipmentId = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");
        var a = ShipmentSimulationDecisionEngine.ChooseScenario(42, shipmentId);
        var b = ShipmentSimulationDecisionEngine.ChooseScenario(42, shipmentId);
        Assert.Equal(a, b);
    }

    [Fact]
    public void Different_seeds_can_yield_different_scenarios()
    {
        var shipmentId = Guid.Parse("11111111-2222-3333-4444-555555555555");
        var seen = new HashSet<SimulationScenario>();
        for (long seed = 1; seed <= 200; seed++)
        {
            seen.Add(ShipmentSimulationDecisionEngine.ChooseScenario(seed, shipmentId));
        }

        Assert.True(seen.Count >= 2);
    }

    [Fact]
    public void Next_action_follows_status_pipeline()
    {
        Assert.Equal(
            ShipmentTransitionAction.HandOver,
            ShipmentSimulationDecisionEngine.NextAction(
                ShipmentStatus.Created,
                SimulationScenario.Deliver,
                alreadyRecordedTransportProblem: false));

        Assert.Equal(
            ShipmentTransitionAction.StartTransit,
            ShipmentSimulationDecisionEngine.NextAction(
                ShipmentStatus.HandedOver,
                SimulationScenario.Return,
                alreadyRecordedTransportProblem: false));

        Assert.Equal(
            ShipmentTransitionAction.RecordTransportProblem,
            ShipmentSimulationDecisionEngine.NextAction(
                ShipmentStatus.InTransit,
                SimulationScenario.TransportProblem,
                alreadyRecordedTransportProblem: false));

        Assert.Equal(
            ShipmentTransitionAction.Deliver,
            ShipmentSimulationDecisionEngine.NextAction(
                ShipmentStatus.InTransit,
                SimulationScenario.TransportProblem,
                alreadyRecordedTransportProblem: true));
    }

    [Fact]
    public void Turn_id_is_stable()
    {
        var runId = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");
        Assert.Equal(
            ShipmentSimulationDecisionEngine.BuildTurnId(runId, 7),
            ShipmentSimulationDecisionEngine.BuildTurnId(runId, 7));
    }
}
