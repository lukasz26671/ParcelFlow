using System.Collections.Concurrent;
using System.ComponentModel;
using System.Reflection;

namespace ParcelFlow.Common;

public static class EnumExtensions
{
    private static readonly ConcurrentDictionary<Enum, string> DisplayNames = new();

    public static string GetDisplayName(this Enum value) =>
        DisplayNames.GetOrAdd(value, static v =>
        {
            var member = v.GetType().GetMember(v.ToString()).FirstOrDefault();
            if (member is null)
                return v.ToString();

            var description = member.GetCustomAttribute<DescriptionAttribute>()?.Description;
            return string.IsNullOrWhiteSpace(description) ? v.ToString() : description;
        });
}
