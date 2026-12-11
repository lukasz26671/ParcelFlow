namespace ParcelFlow.Domain.Entities.Dictionaries;

public sealed class DictionaryItem
{
    private DictionaryItem()
    {
    }

    public DictionaryItemId Id { get; private set; }
    public string DictionaryType { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;

    public static DictionaryItem Create(
        string dictionaryType,
        string code,
        string name,
        DictionaryItemId id) =>
        new()
        {
            Id = id,
            DictionaryType = dictionaryType,
            Code = code,
            Name = name,
        };

    public void Rename(string name) => Name = name;
}
