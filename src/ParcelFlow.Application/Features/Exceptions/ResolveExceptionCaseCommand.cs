using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Exceptions;

public sealed record ResolveExceptionCaseCommand(Guid ExceptionCaseId) : ICommand<ExceptionCaseDetailDto>;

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
            .FirstOrDefaultAsync(c => c.Id == command.ExceptionCaseId, cancellationToken);

        if (exceptionCase is null)
        {
            return Error.NotFound(
                $"Exception case '{command.ExceptionCaseId}' was not found.",
                "exception_case.not_found");
        }

        if (exceptionCase.Status is ExceptionCaseStatus.Resolved or ExceptionCaseStatus.Cancelled)
        {
            return Error.Conflict(
                $"Exception case '{exceptionCase.CaseNumber}' is already {exceptionCase.Status}.",
                "exception_case.already_closed");
        }

        exceptionCase.Status = ExceptionCaseStatus.Resolved;
        exceptionCase.ResolvedAtUtc = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        await audit.WriteAsync(
            "ExceptionCase",
            exceptionCase.Id,
            "Resolved",
            $"Exception {exceptionCase.CaseNumber} resolved",
            cancellationToken);
        await notifier.NotifyChangedAsync("ExceptionCase", exceptionCase.Id, "Resolved", cancellationToken);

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
            exceptionCase.Reason,
            exceptionCase.OpenedAtUtc,
            exceptionCase.ResolvedAtUtc);
    }
}
