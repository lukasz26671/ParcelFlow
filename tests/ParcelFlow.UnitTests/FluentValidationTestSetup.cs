using System.Runtime.CompilerServices;
using FluentValidation;

namespace ParcelFlow.UnitTests;

internal static class FluentValidationTestSetup
{
    [ModuleInitializer]
    internal static void Init()
    {
        ValidatorOptions.Global.PropertyNameResolver = (_, memberInfo, _) =>
            memberInfo is null ? null : ToCamelCase(memberInfo.Name);
    }

    private static string ToCamelCase(string name) =>
        string.IsNullOrEmpty(name)
            ? name
            : char.ToLowerInvariant(name[0]) + name[1..];
}
