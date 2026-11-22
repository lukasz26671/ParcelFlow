namespace ParcelFlow.Application.Authorization;

public static class Workspaces
{
    public const string Office = "office";
    public const string Packing = "packing";
    public const string Sorting = "sorting";
    public const string Shipping = "shipping";
    public const string Supervisor = "supervisor";

    public static IReadOnlyList<string> ResolveAvailable(IReadOnlyCollection<string> permissions)
    {
        var set = permissions as HashSet<string> ?? permissions.ToHashSet(StringComparer.Ordinal);
        var list = new List<string>();
        if (HasOffice(set))
        {
            list.Add(Office);
        }

        if (set.Contains(Permissions.PackagesPack))
        {
            list.Add(Packing);
        }

        if (set.Contains(Permissions.SortationAssign) || set.Contains(Permissions.SortationRead))
        {
            list.Add(Sorting);
        }

        if (set.Contains(Permissions.ShipmentsCreate) || set.Contains(Permissions.ShipmentsRead))
        {
            list.Add(Shipping);
        }

        if (set.Contains(Permissions.ReportsRead) && set.Contains(Permissions.IncidentsResolve))
        {
            list.Add(Supervisor);
        }

        return list;
    }

    private static bool HasOffice(HashSet<string> set) =>
        set.Contains(Permissions.OrdersCreate) ||
        set.Contains(Permissions.UsersManage) ||
        set.Contains(Permissions.SettingsManage) ||
        (set.Contains(Permissions.OrdersRead) && set.Contains(Permissions.PackagesRead) &&
         set.Contains(Permissions.ShipmentsRead));
}
