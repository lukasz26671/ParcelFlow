namespace ParcelFlow.Domain.Entities.Dictionaries;

public sealed record DictionaryEnumRegistration(
    Type EnumType,
    string DictionaryType,
    int IdPrefix);
