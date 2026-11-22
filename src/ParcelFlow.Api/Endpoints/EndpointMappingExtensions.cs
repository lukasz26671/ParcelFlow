using System.Reflection;

namespace ParcelFlow.Api.Endpoints;

public static class EndpointMappingExtensions
{
    public static IEndpointRouteBuilder MapEndpointMappers(
        this IEndpointRouteBuilder endpoints,
        Assembly? assembly = null)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        assembly ??= typeof(IEndpointMapper).Assembly;

        var mappers = assembly.DefinedTypes
            .Where(static type =>
                type is { IsAbstract: false, IsInterface: false } &&
                typeof(IEndpointMapper).IsAssignableFrom(type) &&
                type.GetConstructor(Type.EmptyTypes) is not null)
            .OrderBy(static type => type.FullName, StringComparer.Ordinal)
            .Select(static type => (IEndpointMapper)Activator.CreateInstance(type)!)
            .ToArray();

        foreach (var mapper in mappers)
        {
            mapper.Map(endpoints);
        }

        return endpoints;
    }
}
