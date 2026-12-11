using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Shipments.Simulation;

namespace ParcelFlow.Application.Features.Shipments;

internal static class ShipmentSimulationStatusMapper
{
    public static ShipmentSimulationStatusDto ToDto(
        ShipmentSimulationRun run,
        IReadOnlyList<ShipmentSimulationDecisionLog> recentLogs,
        int eligibleShipmentCount) =>
        new(
            run.Id.Value,
            run.Mode.ToString(),
            run.Status.ToString(),
            run.Status is ShipmentSimulationRunStatus.Running or ShipmentSimulationRunStatus.Paused,
            run.RangeFromUtc,
            run.RangeToUtc,
            run.CurrentVirtualDateUtc,
            run.TurnNumber,
            run.Seed,
            run.SpeedMultiplier,
            run.MaxShipmentsPerTick,
            run.StepsCompleted,
            run.DeliveredCount,
            run.ReturnedCount,
            run.ExceptionCount,
            eligibleShipmentCount,
            run.LastError,
            run.LastCompletedTurnId,
            recentLogs.Select(log => new ShipmentSimulationDecisionLogDto(
                log.Id.Value,
                log.TurnNumber,
                log.TurnId,
                log.ShipmentId.Value,
                log.TrackingNumber,
                log.StatusBefore.ToString(),
                log.StatusAfter.ToString(),
                log.Action.ToString(),
                log.Scenario?.ToString(),
                log.VirtualTimeUtc,
                log.ExceptionCaseId?.Value,
                log.CreatedAtUtc)).ToArray());
}
