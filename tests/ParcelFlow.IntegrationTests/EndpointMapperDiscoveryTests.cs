using ParcelFlow.Api.Endpoints;
using ParcelFlow.Api.Endpoints.Helpers;

namespace ParcelFlow.IntegrationTests;

public sealed class EndpointMapperDiscoveryTests
{
    [Fact]
    public void Api_assembly_exposes_explicit_endpoint_mappers()
    {
        var mappers = EndpointMapperCatalog.DiscoverTypes()
            .Select(type => type.Name)
            .ToArray();

        Assert.Contains(nameof(OrderEndpoints), mappers);
        Assert.Contains(nameof(ReportEndpoints), mappers);
        Assert.Contains(nameof(ConveyorEndpoints), mappers);
        Assert.Contains(nameof(AuditEndpoints), mappers);
        Assert.Contains(nameof(DiagnosticsEndpoints), mappers);
        Assert.True(mappers.Length >= 10);
    }

    [Fact]
    public void Catalog_creates_one_instance_per_discovered_mapper()
    {
        var types = EndpointMapperCatalog.DiscoverTypes();
        var instances = EndpointMapperCatalog.CreateAll();

        Assert.Equal(types.Count, instances.Count);
        Assert.Equal(
            types.Select(t => t.Name).OrderBy(n => n, StringComparer.Ordinal),
            instances.Select(i => i.GetType().Name).OrderBy(n => n, StringComparer.Ordinal));
    }
}
