namespace ParcelFlow.Domain.Ids;

public readonly record struct Id<TTag>(Guid Value) : ITypedId<Id<TTag>>
    where TTag : struct, IIdTag
{
    public static Id<TTag> From(Guid value) => new(value);

    public static Id<TTag> New() => new(Guid.NewGuid());

    public static Id<TTag> Empty => new(Guid.Empty);

    public bool IsEmpty => Value == Guid.Empty;

    public static bool TryParse(string? text, out Id<TTag> id)
    {
        if (Guid.TryParse(text, out var guid))
        {
            id = new(guid);
            return true;
        }

        id = default;
        return false;
    }

    public override string ToString() => Value.ToString();

    public static implicit operator Guid(Id<TTag> id) => id.Value;
}
