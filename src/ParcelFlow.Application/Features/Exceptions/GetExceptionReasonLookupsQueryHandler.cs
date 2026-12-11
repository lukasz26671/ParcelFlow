using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Exceptions;

public sealed class GetExceptionReasonLookupsQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetExceptionReasonLookupsQuery, IReadOnlyList<ExceptionReasonLookupDto>>
{
    public async Task<Result<IReadOnlyList<ExceptionReasonLookupDto>>> HandleAsync(
        GetExceptionReasonLookupsQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var reasons = await db.ExceptionReasonCodes
            .AsNoTracking()
            .Where(r => r.IsActive)
            .OrderBy(r => r.Code)
            .Select(r => new ExceptionReasonLookupDto(r.Id, r.Code, r.Name))
            .ToListAsync(cancellationToken);

        return reasons;
    }
}
