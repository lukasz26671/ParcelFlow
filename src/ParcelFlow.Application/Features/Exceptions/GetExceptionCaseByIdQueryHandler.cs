using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Exceptions;

public sealed class GetExceptionCaseByIdQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetExceptionCaseByIdQuery, ExceptionCaseDetailDto>
{
    public async Task<Result<ExceptionCaseDetailDto>> HandleAsync(
        GetExceptionCaseByIdQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var exceptionCase = await db.ExceptionCases
            .AsNoTracking()
            .Where(c => c.Id == query.ExceptionCaseId)
            .Select(c => new ExceptionCaseDetailDto(
                c.Id,
                c.CaseNumber,
                c.PackageId,
                c.Package != null ? c.Package.PackageNumber : null,
                c.ShipmentId,
                c.Shipment != null ? c.Shipment.TrackingNumber : null,
                c.AssignedEmployeeId,
                c.AssignedEmployee != null
                    ? c.AssignedEmployee.FirstName + " " + c.AssignedEmployee.LastName
                    : null,
                c.Status.ToString(),
                c.ExceptionReasonCodeId,
                c.ExceptionReasonCode != null ? c.ExceptionReasonCode.Code : string.Empty,
                c.Reason,
                c.Notes,
                c.OpenedAtUtc,
                c.ResolvedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);

        if (exceptionCase is null)
        {
            return Error.NotFound(
                $"Sprawa wyjątku '{query.ExceptionCaseId}' nie została znaleziona.",
                ErrorCodes.ExceptionCaseNotFound);
        }

        return exceptionCase;
    }
}
