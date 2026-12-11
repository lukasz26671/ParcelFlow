using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Exceptions;

public sealed class ResolveExceptionCaseCommandHandler(
    IParcelFlowDbContext db,
    IAuditWriter audit,
    IOperationsNotifier notifier)
    : ICommandHandler<ResolveExceptionCaseCommand, ExceptionCaseDetailDto>
{
    public async Task<Result<ExceptionCaseDetailDto>> HandleAsync(
        ResolveExceptionCaseCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var exceptionCase = await db.ExceptionCases
            .Include(c => c.Package)
            .Include(c => c.Shipment)
            .Include(c => c.AssignedEmployee)
            .Include(c => c.ExceptionReasonCode)
            .FirstOrDefaultAsync(c => c.Id == command.ExceptionCaseId, cancellationToken);

        if (exceptionCase is null)
        {
            return Error.NotFound(
                $"Sprawa wyjątku '{command.ExceptionCaseId}' nie została znaleziona.",
                ErrorCodes.ExceptionCaseNotFound);
        }

        if (exceptionCase.Status is ExceptionCaseStatus.Resolved or ExceptionCaseStatus.Cancelled)
        {
            return Error.Conflict(
                $"Sprawa wyjątku '{exceptionCase.CaseNumber}' ma już status {exceptionCase.Status}.",
                ErrorCodes.ExceptionCaseAlreadyClosed);
        }

        exceptionCase.Status = ExceptionCaseStatus.Resolved;
        exceptionCase.ResolvedAtUtc = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        await audit.WriteAsync(
            nameof(ExceptionCase),
            exceptionCase.Id.Value,
            nameof(AuditAction.Resolved),
            $"Exception {exceptionCase.CaseNumber} resolved",
            cancellationToken);
        await notifier.NotifyChangedAsync(nameof(ExceptionCase), exceptionCase.Id.Value,
            nameof(AuditAction.Resolved),
            cancellationToken);

        return new ExceptionCaseDetailDto(
            exceptionCase.Id,
            exceptionCase.CaseNumber,
            exceptionCase.PackageId,
            exceptionCase.Package?.PackageNumber,
            exceptionCase.ShipmentId,
            exceptionCase.Shipment?.TrackingNumber,
            exceptionCase.AssignedEmployeeId,
            exceptionCase.AssignedEmployee is null
                ? null
                : $"{exceptionCase.AssignedEmployee.FirstName} {exceptionCase.AssignedEmployee.LastName}",
            exceptionCase.Status.ToString(),
            exceptionCase.ExceptionReasonCodeId,
            exceptionCase.ExceptionReasonCode?.Code ?? string.Empty,
            exceptionCase.Reason,
            exceptionCase.Notes,
            exceptionCase.OpenedAtUtc,
            exceptionCase.ResolvedAtUtc);
    }
}
