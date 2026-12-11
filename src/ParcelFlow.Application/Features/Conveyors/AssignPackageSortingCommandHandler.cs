using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Packages;
using ParcelFlow.Domain.Entities.Shipments;
using ParcelFlow.Domain.Entities.Warehouse;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Conveyors;

public sealed class AssignPackageSortingCommandHandler(
    IParcelFlowDbContext db,
    IAuditWriter audit,
    IOperationsNotifier notifier)
    : ICommandHandler<AssignPackageSortingCommand, AssignPackageSortingResultDto>
{
    public async Task<Result<AssignPackageSortingResultDto>> HandleAsync(
        AssignPackageSortingCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var package = await db.Packages.FirstOrDefaultAsync(p => p.Id == command.PackageId, cancellationToken);
        if (package is null)
        {
            return Error.NotFound($"Paczka '{command.PackageId}' nie została znaleziona.", ErrorCodes.PackageNotFound);
        }

        var zone = await db.SortingZones
            .Include(z => z.ConveyorLine)
            .FirstOrDefaultAsync(z => z.Id == command.SortingZoneId, cancellationToken);
        if (zone is null)
        {
            return Error.NotFound($"Strefa sortowania '{command.SortingZoneId}' nie została znaleziona.", ErrorCodes.SortingZoneNotFound);
        }

        if (zone.ConveyorLine.Status is ConveyorLineStatus.Offline or ConveyorLineStatus.Faulted)
        {
            return Error.BusinessRule(
                $"Linia przenośnika '{zone.ConveyorLine.Code}' ma status {zone.ConveyorLine.Status} i nie może sortować.",
                ErrorCodes.ConveyorLineUnavailable);
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        if (package.CompleteSorting() is Error sortError)
        {
            await transaction.RollbackAsync(cancellationToken);
            return sortError;
        }

        var shipment = await db.Shipments
            .Where(s => s.PackageId == package.Id)
            .OrderByDescending(s => s.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (shipment is not null)
        {
            shipment.AssignSortingZone(zone.Id);
            db.ShipmentEvents.Add(ShipmentEvent.Create(
                shipment.Id,
                ShipmentEventType.InTransit,
                DateTimeOffset.UtcNow,
                $"Sorted to {zone.Code} on {zone.ConveyorLine.Code}"));
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        await audit.WriteAsync(
            nameof(Package),
            package.Id.Value,
            nameof(AuditAction.Sorted),
            $"Package {package.PackageNumber} → zone {zone.Code}",
            cancellationToken);

        await notifier.NotifyChangedAsync(nameof(Package), package.Id.Value,
            nameof(AuditAction.Sorted),
            cancellationToken);

        return new AssignPackageSortingResultDto(
            package.Id,
            package.PackageNumber,
            package.Status.ToString(),
            zone.Id,
            zone.Code,
            shipment?.Id);
    }
}
