using ParcelFlow.Api.Endpoints;

namespace ParcelFlow.IntegrationTests;

public sealed class EndpointMapperDiscoveryTests
{
    [Fact]
    public void Api_assembly_exposes_parameterless_endpoint_mappers()
    {
        var mappers = typeof(IEndpointMapper).Assembly.DefinedTypes
            .Where(type =>
                type is { IsAbstract: false, IsInterface: false } &&
                typeof(IEndpointMapper).IsAssignableFrom(type) &&
                type.GetConstructor(Type.EmptyTypes) is not null)
            .Select(type => type.Name)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.Contains(nameof(OrderEndpoints), mappers);
        Assert.Contains(nameof(ReportEndpoints), mappers);
        Assert.Contains(nameof(ConveyorEndpoints), mappers);
        Assert.Contains(nameof(AuditEndpoints), mappers);
        Assert.True(mappers.Length >= 10);
    }
}
