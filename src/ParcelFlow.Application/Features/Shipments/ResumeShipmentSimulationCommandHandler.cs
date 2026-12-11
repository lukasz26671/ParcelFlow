using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Shipments.Simulation;

namespace ParcelFlow.Application.Features.Shipments;

public sealed class ResumeShipmentSimulationCommandHandler(
    IParcelFlowDbContext db,
    IAuditWriter audit,
    IOperationsNotifier notifier)
    : ICommandHandler<ResumeShipmentSimulationCommand, ShipmentSimulationStatusDto>
{
    public async Task<Result<ShipmentSimulationStatusDto>> HandleAsync(
        ResumeShipmentSimulationCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var now = DateTimeOffset.UtcNow;
        var run = await ShipmentSimulationRunStore.GetOrCreateAsync(db, now, cancellationToken);

        if (run.Status != ShipmentSimulationRunStatus.Paused)
        {
            return Error.BusinessRule(
                "Można wznowić tylko wstrzymaną symulację.",
                ErrorCodes.ShipmentSimulationInvalidState);
        }

        run.Resume(now);
        await db.SaveChangesAsync(cancellationToken);

        await audit.WriteAsync(
            nameof(ShipmentSimulationRun),
            run.Id.Value,
            nameof(AuditAction.StatusChanged),
            "Simulation resumed",
            cancellationToken);
        await notifier.NotifyChangedAsync(
            nameof(ShipmentSimulationRun),
            run.Id.Value,
            nameof(AuditAction.StatusChanged),
            cancellationToken);

        return await ShipmentSimulationRunStore.ToStatusDtoAsync(db, run, cancellationToken);
    }
}
