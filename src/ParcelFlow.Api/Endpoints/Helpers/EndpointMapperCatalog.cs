using System.Reflection;

namespace ParcelFlow.Api.Endpoints.Helpers;

public static class EndpointMapperCatalog
{
    public static IReadOnlyList<IEndpointMapper> CreateAll()
    {
        return typeof(IEndpointMapper).Assembly.DefinedTypes
            .Where(IsConcreteEndpointMapper)
            .OrderBy(type => type.FullName, StringComparer.Ordinal)
            .Select(type => (IEndpointMapper)Activator.CreateInstance(type)!)
            .ToArray();
    }

    public static IReadOnlyList<TypeInfo> DiscoverTypes()
    {
        return typeof(IEndpointMapper).Assembly.DefinedTypes
            .Where(IsConcreteEndpointMapper)
            .OrderBy(type => type.FullName, StringComparer.Ordinal)
            .ToArray();
    }

    private static bool IsConcreteEndpointMapper(TypeInfo type) =>
        type is { IsAbstract: false, IsInterface: false } &&
        typeof(IEndpointMapper).IsAssignableFrom(type) &&
        type.GetConstructor(Type.EmptyTypes) is not null;
}
