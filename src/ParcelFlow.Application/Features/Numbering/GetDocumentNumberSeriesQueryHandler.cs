using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Numbering;

public sealed class GetDocumentNumberSeriesQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetDocumentNumberSeriesQuery, IReadOnlyList<DocumentNumberSeriesDto>>
{
    public async Task<Result<IReadOnlyList<DocumentNumberSeriesDto>>> HandleAsync(
        GetDocumentNumberSeriesQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var items = await db.DocumentNumberSeries
            .AsNoTracking()
            .OrderBy(series => series.Series)
            .ThenBy(series => series.PeriodYear)
            .Select(series => new DocumentNumberSeriesDto(
                series.Series,
                series.PeriodYear,
                series.NextValue))
            .ToListAsync(cancellationToken);

        return items;
    }
}
