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

        var permissions = Current.Permissions;
        var required = path switch
        {
            "/" or "/orders" or "/customers" or "/products" => new[] { "Orders.Read" },
            "/packages" => new[] { "Packages.Read" },
            "/packing" or "/work/packing" => new[] { "Packages.Pack" },
            "/work/sorting" or "/conveyors" => new[] { "Sortation.Read" },
            "/work/shipping" or "/shipments" => new[] { "Shipments.Read" },
            "/work/shipping-simulator" => new[] { "Shipments.Simulate" },
            "/exceptions" => new[] { "Incidents.Read" },
            "/reports" => new[] { "Reports.Read" },
            "/system" => new[] { "System.Read" },
            "/work/supervisor" => new[] { "Reports.Read", "Incidents.Resolve" },
            _ => Array.Empty<string>(),
        };

        return required.Length == 0 ||
            required.All(permission => permissions.Contains(permission, StringComparer.OrdinalIgnoreCase));
    }
}
