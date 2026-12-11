using Asp.Versioning;
using ParcelFlow.Api.Configuration;
using ParcelFlow.Api.Endpoints.Helpers;

namespace ParcelFlow.Api.Endpoints;

public static class EndpointMappingExtensions
{
    public static IEndpointRouteBuilder MapParcelFlowApi(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);

        var versionSet = app.NewApiVersionSet("ParcelFlow")
            .HasApiVersion(new ApiVersion(ApiRouteConstants.MajorVersion, ApiRouteConstants.MinorVersion))
            .ReportApiVersions()
            .Build();

        var api = app.MapGroup(ApiRouteConstants.VersionedRoot)
            .WithApiVersionSet(versionSet)
            .MapToApiVersion(ApiRouteConstants.MajorVersion, ApiRouteConstants.MinorVersion)
            .RequireRateLimiting(RateLimitPolicyNames.Api);

        MapExplicit(api);
        return app;
    }

    private static void MapExplicit(RouteGroupBuilder api)
    {
        foreach (var mapper in EndpointMapperCatalog.CreateAll())
        {
            mapper.Map(api);
        }
    }
}
