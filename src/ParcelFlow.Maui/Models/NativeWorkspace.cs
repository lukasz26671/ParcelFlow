namespace ParcelFlow.Maui;

public sealed class NativeWorkspace
{
    public string Id { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Route { get; init; } = string.Empty;
    public string[] AnyOf { get; init; } = [];
    public string[] AllOf { get; init; } = [];

    public bool IsAvailable(IReadOnlyCollection<string> permissions)
    {
        var permissionSet = new HashSet<string>(permissions, StringComparer.OrdinalIgnoreCase);
        return AllOf.Length > 0
            ? AllOf.All(permissionSet.Contains)
            : AnyOf.Any(permissionSet.Contains);
    }
}
