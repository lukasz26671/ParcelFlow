using ParcelFlow.Application.Common.Cqrs;

namespace ParcelFlow.Application.Features.Numbering;

public sealed record GetDocumentNumberSeriesQuery
    : IQuery<IReadOnlyList<DocumentNumberSeriesDto>>;
