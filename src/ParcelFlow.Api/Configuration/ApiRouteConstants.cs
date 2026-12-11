namespace ParcelFlow.Api.Configuration;

public static class ApiRouteConstants
{
    public const string Prefix = "api";
    public const string VersionConstraint = "v{version:apiVersion}";
    public const string VersionedRoot = $"/{Prefix}/{VersionConstraint}";
    public const int MajorVersion = 1;
    public const int MinorVersion = 0;
    public const string OpenApiDocumentName = "v1";
    public const string OpenApiTitle = "ParcelFlow API";
}
