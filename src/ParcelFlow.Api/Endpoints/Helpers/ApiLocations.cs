using ParcelFlow.Api.Configuration;

namespace ParcelFlow.Api.Endpoints.Helpers;

public static class ApiLocations
{
    public static string V1(string relativePath) => $"/{ApiRouteConstants.Prefix}/v{ApiRouteConstants.MajorVersion}/{relativePath.TrimStart('/')}";
}
