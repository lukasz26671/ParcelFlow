namespace ParcelFlow.Domain.Entities.Dictionaries;

/// <summary>Canonical dictionary rows built from registered enums (seed + HasData).</summary>
public static class DictionaryCatalog
{
    public static IReadOnlyList<DictionaryItemSeed> All { get; } = BuildAll();

    private static IReadOnlyList<DictionaryItemSeed> BuildAll()
    {
        var items = new List<DictionaryItemSeed>();
        foreach (var registration in DictionaryRegistrations.All)
        {
            foreach (Enum value in Enum.GetValues(registration.EnumType))
            {
                var underlying = Convert.ToInt32(value);
                items.Add(new DictionaryItemSeed(
                    DictionaryItemId.From(checked(registration.IdPrefix + underlying)),
                    registration.DictionaryType,
                    value.ToString(),
                    DictionaryItemIds.GetDisplayName(value)));
            }
        }

        return items;
    }
}
