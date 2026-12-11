using ParcelFlow.Application.Common.Cqrs;

namespace ParcelFlow.Application.Features.Dictionaries;

public sealed record GetDictionaryItemLookupsQuery(string? Type)
    : IQuery<IReadOnlyList<DictionaryItemLookupDto>>;
