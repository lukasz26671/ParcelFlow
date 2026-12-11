using ParcelFlow.Domain.Entities.Exceptions;

namespace ParcelFlow.Domain.Entities.Shipments.Simulation
{
    public sealed class ShipmentSimulationDecisionLog
    {
        private ShipmentSimulationDecisionLog()
        {
        }

        public ShipmentSimulationDecisionLogId Id { get; private set; }
        public ShipmentSimulationRunId RunId { get; private set; }
        public long TurnNumber { get; private set; }
        public string TurnId { get; private set; } = string.Empty;
        public ShipmentId ShipmentId { get; private set; }
        public string TrackingNumber { get; private set; } = string.Empty;
        public ShipmentStatus StatusBefore { get; private set; }
        public ShipmentStatus StatusAfter { get; private set; }
        public ShipmentTransitionAction Action { get; private set; }
        public SimulationScenario? Scenario { get; private set; }
        public DateTimeOffset VirtualTimeUtc { get; private set; }
        public long Seed { get; private set; }
        public ExceptionCaseId? ExceptionCaseId { get; private set; }
        public DateTimeOffset CreatedAtUtc { get; private set; }

        public ShipmentSimulationRun Run { get; private set; } = null!;
        public Shipment Shipment { get; private set; } = null!;
        public ExceptionCase? ExceptionCase { get; private set; }

        public static ShipmentSimulationDecisionLog Create(
            ShipmentSimulationRunId runId,
            long turnNumber,
            string turnId,
            ShipmentId shipmentId,
            string trackingNumber,
            ShipmentStatus statusBefore,
            ShipmentStatus statusAfter,
            ShipmentTransitionAction action,
            SimulationScenario? scenario,
            DateTimeOffset virtualTimeUtc,
            long seed,
            ExceptionCaseId? exceptionCaseId,
            DateTimeOffset createdAtUtc) =>
            new()
            {
                Id = ShipmentSimulationDecisionLogId.New(),
                RunId = runId,
                TurnNumber = turnNumber,
                TurnId = turnId,
                ShipmentId = shipmentId,
                TrackingNumber = trackingNumber,
                StatusBefore = statusBefore,
                StatusAfter = statusAfter,
                Action = action,
                Scenario = scenario,
                VirtualTimeUtc = virtualTimeUtc,
                Seed = seed,
                ExceptionCaseId = exceptionCaseId,
                CreatedAtUtc = createdAtUtc,
            };
    }
}
