namespace ParcelFlow.Application.Authorization;

public static class RolePermissionMap
{
    private static readonly IReadOnlyDictionary<string, IReadOnlySet<string>> Map =
        new Dictionary<string, IReadOnlySet<string>>(StringComparer.OrdinalIgnoreCase)
        {
            [ParcelFlowRoles.Packer] = new HashSet<string>(StringComparer.Ordinal)
            {
                Permissions.OrdersRead,
                Permissions.PackagesRead,
                Permissions.PackagesPack,
                Permissions.PackagesLabelPrint,
                Permissions.IncidentsRead,
                Permissions.IncidentsCreate,
            },
            [ParcelFlowRoles.Sorter] = new HashSet<string>(StringComparer.Ordinal)
            {
                Permissions.PackagesRead,
                Permissions.SortationRead,
                Permissions.SortationAssign,
                Permissions.IncidentsRead,
                Permissions.IncidentsCreate,
            },
            [ParcelFlowRoles.ShippingClerk] = new HashSet<string>(StringComparer.Ordinal)
            {
                Permissions.PackagesRead,
                Permissions.PackagesLabelPrint,
                Permissions.ShipmentsRead,
                Permissions.ShipmentsCreate,
                Permissions.IncidentsRead,
                Permissions.IncidentsCreate,
            },
            [ParcelFlowRoles.Supervisor] = new HashSet<string>(StringComparer.Ordinal)
            {
                Permissions.OrdersRead,
                Permissions.OrdersCreate,
                Permissions.PackagesRead,
                Permissions.PackagesPack,
                Permissions.PackagesLabelPrint,
                Permissions.SortationRead,
                Permissions.SortationAssign,
                Permissions.ShipmentsRead,
                Permissions.ShipmentsCreate,
                Permissions.ShipmentsSimulate,
                Permissions.IncidentsRead,
                Permissions.IncidentsCreate,
                Permissions.IncidentsResolve,
                Permissions.ReportsRead,
                Permissions.SystemRead,
            },
            [ParcelFlowRoles.Administrator] = new HashSet<string>(Permissions.All, StringComparer.Ordinal),
            [ParcelFlowRoles.Viewer] = new HashSet<string>(StringComparer.Ordinal)
            {
                Permissions.OrdersRead,
                Permissions.PackagesRead,
                Permissions.SortationRead,
                Permissions.ShipmentsRead,
                Permissions.IncidentsRead,
                Permissions.ReportsRead,
                Permissions.SystemRead,
                Permissions.UsersRead,
            },
        };

    public static IReadOnlySet<string> ForRole(string role)
    {
        if (string.IsNullOrWhiteSpace(role))
        {
            return new HashSet<string>(StringComparer.Ordinal);
        }

        return Map.TryGetValue(role.Trim(), out var set)
            ? set
            : new HashSet<string>(StringComparer.Ordinal);
    }

    public static IReadOnlySet<string> ForRoles(IEnumerable<string> roles)
    {
        var result = new HashSet<string>(StringComparer.Ordinal);
        foreach (var role in roles)
        {
            result.UnionWith(ForRole(role));
        }

        return result;
    }

    public static bool IsKnownRole(string role) =>
        !string.IsNullOrWhiteSpace(role) && Map.ContainsKey(role.Trim());
}
