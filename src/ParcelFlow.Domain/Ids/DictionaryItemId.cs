namespace ParcelFlow.Domain.Ids;

/// <summary>Stable integer dictionary key (ranges: 1xxx orders, 2xxx packages, 3xxx shipments, …).</summary>
public readonly record struct DictionaryItemId(int Value)
{
    public static DictionaryItemId From(int value) => new(value);

    public static bool TryParse(string? text, out DictionaryItemId id)
    {
        if (int.TryParse(text, out var value))
        {
            id = new(value);
            return true;
        }

        id = default;
        return false;
    }

    public override string ToString() => Value.ToString();

    public static implicit operator int(DictionaryItemId id) => id.Value;
}
