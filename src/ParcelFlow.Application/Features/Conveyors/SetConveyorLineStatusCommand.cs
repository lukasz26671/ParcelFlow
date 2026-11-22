using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Conveyors;

public sealed record SetConveyorLineStatusCommand(Guid ConveyorLineId, ConveyorLineStatus Status)
    : ICommand<ConveyorLineListItemDto>;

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
                $"Conveyor line '{command.ConveyorLineId}' was not found.",
                "conveyor_line.not_found");
        }

        line.Status = command.Status;
        await db.SaveChangesAsync(cancellationToken);

        await audit.WriteAsync(
            "ConveyorLine",
            line.Id,
            "StatusChanged",
            $"Line {line.Code} → {line.Status}",
            cancellationToken);
        await notifier.NotifyChangedAsync("ConveyorLine", line.Id, "StatusChanged", cancellationToken);

        return new ConveyorLineListItemDto(
            line.Id,
            line.Code,
            line.Name,
            line.Status.ToString(),
            line.IsActive,
            line.SortingZones.Count);
    }
}
