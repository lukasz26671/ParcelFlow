namespace ParcelFlow.Domain.Entities;

/// <summary>
/// Seeded turn-based decision helper. Identical (seed, turn, shipmentId) always yields the same scenario/action.
/// </summary>
public static class ShipmentSimulationDecisionEngine
{
    /// <summary>Stable terminal/problem outcome for a shipment within a run (seed + shipment only).</summary>
    public static SimulationScenario ChooseScenario(long seed, Guid shipmentId)
    {
        var roll = DeriveUnitInterval(seed, shipmentId.GetHashCode(), salt: 0x51A11);
        if (roll < 0.70d)
        {
            return SimulationScenario.Deliver;
        }

        if (roll < 0.90d)
        {
            return SimulationScenario.Return;
        }

        return SimulationScenario.TransportProblem;
    }

    /// <summary>Virtual-day delay before terminal action (0–2), from seed + shipment.</summary>
    public static int ChooseTransitDelayDays(long seed, Guid shipmentId)
    {
        var roll = DeriveUnitInterval(seed, shipmentId.GetHashCode(), salt: 0xDE1A4);
        return (int)Math.Floor(roll * 3d);
    }

    public static ShipmentTransitionAction NextAction(
        ShipmentStatus status,
        SimulationScenario scenario,
        bool alreadyRecordedTransportProblem)
    {
        return status switch
        {
            ShipmentStatus.Created => ShipmentTransitionAction.HandOver,
            ShipmentStatus.HandedOver => ShipmentTransitionAction.StartTransit,
            ShipmentStatus.InTransit when scenario == SimulationScenario.TransportProblem &&
                                          !alreadyRecordedTransportProblem =>
                ShipmentTransitionAction.RecordTransportProblem,
            ShipmentStatus.InTransit when scenario == SimulationScenario.Return =>
                ShipmentTransitionAction.Return,
            ShipmentStatus.InTransit => ShipmentTransitionAction.Deliver,
            _ => throw new InvalidOperationException(
                $"Brak akcji symulacji dla statusu '{status}' i scenariusza '{scenario}'."),
        };
    }

    public static string BuildTurnId(Guid runId, long turnNumber) =>
        $"{runId:N}:{turnNumber}";

    /// <summary>
    /// Deterministic unit interval in [0, 1) from seed components (no shared Random state).
    /// </summary>
    public static double DeriveUnitInterval(long seed, int shipmentHash, int salt)
    {
        unchecked
        {
            var mixed = (ulong)seed;
            mixed ^= (ulong)(uint)shipmentHash * 0x9E3779B97F4A7C15UL;
            mixed ^= (ulong)(uint)salt * 0xBF58476D1CE4E5B9UL;
            mixed ^= mixed >> 30;
            mixed *= 0xBF58476D1CE4E5B9UL;
            mixed ^= mixed >> 27;
            mixed *= 0x94D049BB133111EBUL;
            mixed ^= mixed >> 31;
            return (mixed & 0x1FFFFFFFFFFFFFUL) / (double)0x20000000000000UL;
        }
    }
}
