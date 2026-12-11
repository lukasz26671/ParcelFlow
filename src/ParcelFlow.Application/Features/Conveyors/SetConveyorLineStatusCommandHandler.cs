using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Domain.Entities.Warehouse;

namespace ParcelFlow.Application.Features.Conveyors;

public sealed class SetConveyorLineStatusCommandHandler(
    IParcelFlowDbContext db,
    IAuditWriter audit,
    IOperationsNotifier notifier)
    : ICommandHandler<SetConveyorLineStatusCommand, ConveyorLineListItemDto>
{
    public async Task<Result<ConveyorLineListItemDto>> HandleAsync(
        SetConveyorLineStatusCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var line = await db.ConveyorLines
            .Include(l => l.SortingZones)
            .FirstOrDefaultAsync(l => l.Id == command.ConveyorLineId, cancellationToken);

        if (line is null)
        {
            return Error.NotFound(
                $"Linia przenośnika '{command.ConveyorLineId}' nie została znaleziona.",
                ErrorCodes.ConveyorLineNotFound);
        }

        line.SetStatus(command.Status);
        await db.SaveChangesAsync(cancellationToken);

        await audit.WriteAsync(
            nameof(ConveyorLine),
            line.Id.Value,
            nameof(AuditAction.StatusChanged),
            $"Line {line.Code} → {line.Status}",
            cancellationToken);
        await notifier.NotifyChangedAsync(nameof(ConveyorLine), line.Id.Value, nameof(AuditAction.StatusChanged), cancellationToken);

        return new ConveyorLineListItemDto(
            line.Id,
            line.Code,
            line.Name,
            line.Status.ToString(),
            line.IsActive,
            line.SortingZones.Count);
    }
}
