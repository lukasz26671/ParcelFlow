namespace ParcelFlow.Maui.Services;

public static class ResourceNavigator
{
    private static readonly Stack<string> History = new();

    public static async Task OpenAsync(
        Page host,
        ResourceKind kind,
        ParcelFlowApiClient api,
        SessionService? session,
        string entityId,
        string? searchHint = null)
    {
        _ = api;
        _ = session;
        _ = host;

        if (Shell.Current is null)
            return;

        RememberCurrentLocation();

        var route = ShellRoutes.ForResource(kind);
        var query = new List<string>
        {
            // Cache-buster so Shell re-applies QueryProperty when opening another record
            // of the same resource kind (same absolute route).
            "nav=" + DateTime.UtcNow.Ticks.ToString(System.Globalization.CultureInfo.InvariantCulture),
        };
        if (!string.IsNullOrWhiteSpace(entityId))
            query.Add("select=" + Uri.EscapeDataString(entityId));
        if (!string.IsNullOrWhiteSpace(searchHint))
            query.Add("q=" + Uri.EscapeDataString(searchHint));
        route += "?" + string.Join("&", query);

        await Shell.Current.GoToAsync(route);
    }

    public static async Task GoBackAsync(Page host)
    {
        _ = host;
        if (Shell.Current is null)
            return;

        if (History.Count > 0)
        {
            await Shell.Current.GoToAsync(History.Pop());
            return;
        }

        if (Shell.Current.Navigation.NavigationStack.Count > 1)
            await Shell.Current.Navigation.PopAsync();
    }

    private static void RememberCurrentLocation()
    {
        var location = Shell.Current?.CurrentState?.Location?.ToString();
        if (string.IsNullOrWhiteSpace(location))
            return;

        if (History.Count > 0 &&
            string.Equals(History.Peek(), location, StringComparison.OrdinalIgnoreCase))
            return;

        History.Push(location);
    }
}
