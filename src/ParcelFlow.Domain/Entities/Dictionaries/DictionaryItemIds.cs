using System.ComponentModel;
using System.Reflection;

namespace ParcelFlow.Domain.Entities.Dictionaries;

/// <summary>
/// Maps registered status enums to stable int ids via reflection:
/// <c>IdPrefix + (int)enumValue</c> (OrderStatus → 1xxx, PackageStatus → 2xxx, …).
/// </summary>
public static class DictionaryItemIds
{
    public static DictionaryItemId For<TEnum>(TEnum value)
        where TEnum : struct, Enum
    {
        var registration = DictionaryRegistrations.For(typeof(TEnum));
        var underlying = Convert.ToInt32(value);
        if (!Enum.IsDefined(typeof(TEnum), value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, $"Undefined {typeof(TEnum).Name} value.");
        }

        return DictionaryItemId.From(checked(registration.IdPrefix + underlying));
    }

    public static TEnum ToEnum<TEnum>(int id)
        where TEnum : struct, Enum
    {
        var registration = DictionaryRegistrations.For(typeof(TEnum));
        var underlying = checked(id - registration.IdPrefix);
        if (!Enum.IsDefined(typeof(TEnum), underlying))
        {
            throw new ArgumentOutOfRangeException(nameof(id), id, $"Unknown {typeof(TEnum).Name} dictionary id.");
        }

        return (TEnum)Enum.ToObject(typeof(TEnum), underlying);
    }

    public static string GetDisplayName(Enum value)
    {
        var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
        var description = member?.GetCustomAttribute<DescriptionAttribute>()?.Description;
        return string.IsNullOrWhiteSpace(description) ? value.ToString() : description;
    }
}
