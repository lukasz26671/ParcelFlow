namespace ParcelFlow.Domain.Entities.Dictionaries;

public sealed record DictionaryItemSeed(
    DictionaryItemId Id,
    string DictionaryType,
    string Code,
    string Name);
