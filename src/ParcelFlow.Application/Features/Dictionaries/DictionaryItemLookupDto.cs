using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Dictionaries;

public sealed record DictionaryItemLookupDto(
    DictionaryItemId Id,
    string DictionaryType,
    string Code,
    string Name);
