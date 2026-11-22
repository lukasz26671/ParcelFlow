using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Workflow;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Conveyors;

public sealed record AssignPackageSortingCommand(Guid PackageId, Guid SortingZoneId)
    : ICommand<AssignPackageSortingResultDto>;

public sealed record AssignPackageSortingResultDto(
    Guid PackageId,
    string PackageNumber,
    string Status,
    Guid SortingZoneId,
    string SortingZoneCode,
    Guid? ShipmentId);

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
            return Error.NotFound($"Package '{command.PackageId}' was not found.", "package.not_found");
        }

        if (!FulfillmentRules.CanSortPackage(package.Status))
        {
            return Error.BusinessRule(
                FulfillmentRules.SortPackageBlockedReason(package.Status),
                "package.sort_not_allowed");
        }

        var zone = await db.SortingZones
            .Include(z => z.ConveyorLine)
            .FirstOrDefaultAsync(z => z.Id == command.SortingZoneId, cancellationToken);
        if (zone is null)
        {
            return Error.NotFound($"Sorting zone '{command.SortingZoneId}' was not found.", "sorting_zone.not_found");
        }

        if (zone.ConveyorLine.Status == ConveyorLineStatus.Offline ||
            zone.ConveyorLine.Status == ConveyorLineStatus.Faulted)
        {
            return Error.BusinessRule(
                $"Conveyor line '{zone.ConveyorLine.Code}' is {zone.ConveyorLine.Status} and cannot sort.",
                "conveyor_line.unavailable");
        }

        // Sorting complete for this simulator step → ready for shipping handover.
        package.Status = PackageStatus.ReadyForHandover;

        var shipment = await db.Shipments
            .Where(s => s.PackageId == package.Id)
            .OrderByDescending(s => s.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (shipment is not null)
        {
            shipment.SortingZoneId = zone.Id;
            db.ShipmentEvents.Add(new ShipmentEvent
            {
                Id = Guid.NewGuid(),
                ShipmentId = shipment.Id,
                EventType = ShipmentEventType.InTransit,
                OccurredAtUtc = DateTimeOffset.UtcNow,
                Notes = $"Sorted to {zone.Code} on {zone.ConveyorLine.Code}",
            });
        }

        await db.SaveChangesAsync(cancellationToken);

        await audit.WriteAsync(
            "Package",
            package.Id,
            "Sorted",
            $"Package {package.PackageNumber} → zone {zone.Code}",
            cancellationToken);
        await notifier.NotifyChangedAsync("Package", package.Id, "Sorted", cancellationToken);

        return new AssignPackageSortingResultDto(
            package.Id,
            package.PackageNumber,
            package.Status.ToString(),
            zone.Id,
            zone.Code,
            shipment?.Id);
    }
}
