using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Shipments;
using ParcelFlow.Domain.Entities.Shipments.Simulation;

namespace ParcelFlow.Application.Features.Shipments;

internal static class ShipmentSimulationRunStore
{
    public static async Task<ShipmentSimulationRun> GetOrCreateAsync(
        IParcelFlowDbContext db,
        DateTimeOffset nowUtc,
        CancellationToken cancellationToken)
    {
        var run = await db.ShipmentSimulationRuns
            .OrderByDescending(r => r.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (run is not null)
        {
            return run;
        }

        run = ShipmentSimulationRun.CreateIdle(nowUtc);
        db.ShipmentSimulationRuns.Add(run);
        await db.SaveChangesAsync(cancellationToken);
        return run;
    }

    public static Task<List<ShipmentSimulationDecisionLog>> LoadRecentLogsAsync(
        IParcelFlowDbContext db,
        ShipmentSimulationRunId runId,
        int take,
        CancellationToken cancellationToken) =>
        db.ShipmentSimulationDecisionLogs
            .AsNoTracking()
            .Where(l => l.RunId == runId)
            .OrderByDescending(l => l.CreatedAtUtc)
            .Take(take)
            .ToListAsync(cancellationToken);

    public static Task<int> CountEligibleShipmentsAsync(
        IParcelFlowDbContext db,
        CancellationToken cancellationToken) =>
        db.Shipments.CountAsync(
            s => ShipmentStatuses.Active.Contains(s.Status) &&
                 !s.Events.Any(e => e.EventType == ShipmentEventType.Exception),
            cancellationToken);

    public static async Task<ShipmentSimulationStatusDto> ToStatusDtoAsync(
        IParcelFlowDbContext db,
        ShipmentSimulationRun run,
        CancellationToken cancellationToken)
    {
        var logs = await LoadRecentLogsAsync(db, run.Id, 40, cancellationToken);
        var eligible = await CountEligibleShipmentsAsync(db, cancellationToken);
        return ShipmentSimulationStatusMapper.ToDto(run, logs, eligible);
    }
}
