using System.Text.Json;
using Microsoft.Maui.Storage;

namespace ParcelFlow.Maui;

public sealed class NativeSessionService(ParcelFlowApiClient api)
{
    public NativeSession? Current { get; private set; }

    public async Task<NativeSession> RefreshAsync(CancellationToken cancellationToken = default)
    {
        var node = await api.GetAsync("/api/session", cancellationToken);
        Current = node?.Deserialize<NativeSession>(ParcelFlowApiClient.JsonOptions) ?? new NativeSession();
        return Current;
    }

    public async Task<IReadOnlyList<NativePersona>> GetPersonasAsync(CancellationToken cancellationToken = default)
    {
        var node = await api.GetAsync("/api/session/personas", cancellationToken);
        if (node is not System.Text.Json.Nodes.JsonArray array)
        {
            return [];
        }

        return array.Deserialize<List<NativePersona>>(ParcelFlowApiClient.JsonOptions) ?? [];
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
        {
            return false;
        }

        var permissionSet = new HashSet<string>(Current.Permissions, StringComparer.OrdinalIgnoreCase);
        var required = path switch
        {
            "/" or "/orders" or "/customers" or "/products" => new[] { "Orders.Read" },
            "/packages" => new[] { "Packages.Read" },
            "/packing" or "/work/packing" => new[] { "Orders.Read", "Packages.Pack" },
            "/work/sorting" or "/conveyors" => Array.Empty<string>(),
            "/work/shipping" => new[] { "Shipments.Create" },
            "/shipments" => new[] { "Shipments.Read" },
            "/work/shipping-simulator" => new[] { "Shipments.Simulate" },
            "/exceptions" => new[] { "Incidents.Read" },
            "/reports" => new[] { "Reports.Read" },
            "/system" => new[] { "System.Read" },
            "/work/supervisor" => new[] { "Orders.Read", "Incidents.Read", "Shipments.Read", "Sortation.Read" },
            _ => Array.Empty<string>(),
        };

        if (!required.All(permissionSet.Contains))
            return false;

        if (path is "/work/sorting" or "/conveyors")
            return permissionSet.Contains("Sortation.Read") || permissionSet.Contains("Sortation.Assign");

        if (path == "/work/supervisor")
            return permissionSet.Contains("Packages.Read") || permissionSet.Contains("Shipments.Create");

        return true;
    }
}
