namespace ParcelFlow.Domain.Ids;

public interface ITypedId<TSelf>
    where TSelf : struct, ITypedId<TSelf>
{
    Guid Value { get; }

    static abstract TSelf From(Guid value);

    static abstract bool TryParse(string? text, out TSelf id);
}
