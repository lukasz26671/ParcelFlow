using System.Text.Json;
using Microsoft.Maui.Storage;

namespace ParcelFlow.Maui.Services;

public sealed class SessionService(ParcelFlowApiClient api)
{
    private static readonly IReadOnlyDictionary<string, AccessRule> AccessRules =
        new Dictionary<string, AccessRule>(StringComparer.OrdinalIgnoreCase)
        {
            [ShellRoutes.PathRoot] = AccessRule.Require(AppPermissions.OrdersRead),
            [ShellRoutes.PathOrders] = AccessRule.Require(AppPermissions.OrdersRead),
            [ShellRoutes.PathCustomers] = AccessRule.Require(AppPermissions.OrdersRead),
            [ShellRoutes.PathProducts] = AccessRule.Require(AppPermissions.OrdersRead),
            [ShellRoutes.PathPackages] = AccessRule.Require(AppPermissions.PackagesRead),
            [ShellRoutes.PathPacking] = AccessRule.Require(AppPermissions.OrdersRead, AppPermissions.PackagesPack),
            [ShellRoutes.PathWorkPacking] = AccessRule.Require(AppPermissions.OrdersRead, AppPermissions.PackagesPack),
            [ShellRoutes.PathWorkSorting] = AccessRule.Any(AppPermissions.SortationRead, AppPermissions.SortationAssign),
            [ShellRoutes.PathConveyors] = AccessRule.Any(AppPermissions.SortationRead, AppPermissions.SortationAssign),
            [ShellRoutes.PathWorkShipping] = AccessRule.Require(AppPermissions.ShipmentsCreate),
            [ShellRoutes.PathShipments] = AccessRule.Require(AppPermissions.ShipmentsRead),
            [ShellRoutes.PathWorkSimulator] = AccessRule.Require(AppPermissions.ShipmentsSimulate),
            [ShellRoutes.PathExceptions] = AccessRule.Require(AppPermissions.IncidentsRead),
            [ShellRoutes.PathReports] = AccessRule.Require(AppPermissions.ReportsRead),
            [ShellRoutes.PathSystem] = AccessRule.Require(AppPermissions.SystemRead),
            [ShellRoutes.PathReferenceData] = AccessRule.Require(AppPermissions.SystemRead),
            [ShellRoutes.PathWorkSupervisor] = AccessRule.RequireAllAndAny(
                [AppPermissions.OrdersRead, AppPermissions.IncidentsRead, AppPermissions.ShipmentsRead, AppPermissions.SortationRead],
                [AppPermissions.PackagesRead, AppPermissions.ShipmentsCreate]),
        };

    public Session? Current { get; private set; }

    public async Task<Session> RefreshAsync(CancellationToken cancellationToken = default)
    {
        var node = await api.GetAsync(ApiRoutes.Session, cancellationToken);
        Current = node?.Deserialize<Session>(ParcelFlowApiClient.JsonOptions) ?? new Session();
        return Current;
    }

    public async Task<IReadOnlyList<Persona>> GetPersonasAsync(CancellationToken cancellationToken = default)
    {
        var node = await api.GetAsync(ApiRoutes.SessionPersonas, cancellationToken);
        if (node is not System.Text.Json.Nodes.JsonArray array)
            return [];

        return array.Deserialize<List<Persona>>(ParcelFlowApiClient.JsonOptions) ?? [];
    }

    public void SwitchPersona(string key)
    {
        Preferences.Default.Set(ParcelFlowApiClient.DemoPersonaPreferenceKey, key);
        Preferences.Default.Remove(ParcelFlowApiClient.ImpersonationPreferenceKey);
        Current = null;
    }

    public void StartImpersonation(string key)
    {
        Preferences.Default.Set(ParcelFlowApiClient.ImpersonationPreferenceKey, key);
        Current = null;
    }

    public void StopImpersonation()
    {
        Preferences.Default.Remove(ParcelFlowApiClient.ImpersonationPreferenceKey);
        Current = null;
    }

    public bool Can(string permission) =>
        Current?.Permissions.Contains(permission, StringComparer.OrdinalIgnoreCase) == true;

    public bool CanAccess(string path)
    {
        if (Current is null)
            return false;

        if (!AccessRules.TryGetValue(path, out var rule))
            return true;

        var permissions = new HashSet<string>(Current.Permissions, StringComparer.OrdinalIgnoreCase);
        if (!rule.AllOf.All(permissions.Contains))
            return false;

        return rule.AnyOf.Count == 0 || rule.AnyOf.Any(permissions.Contains);
    }

    private sealed class AccessRule
    {
        public IReadOnlyList<string> AllOf { get; init; } = Array.Empty<string>();
        public IReadOnlyList<string> AnyOf { get; init; } = Array.Empty<string>();

        public static AccessRule Require(params string[] allOf) => new() { AllOf = allOf };
        public static AccessRule Any(params string[] anyOf) => new() { AnyOf = anyOf };

        public static AccessRule RequireAllAndAny(string[] allOf, string[] anyOf) =>
            new() { AllOf = allOf, AnyOf = anyOf };
    }
}
