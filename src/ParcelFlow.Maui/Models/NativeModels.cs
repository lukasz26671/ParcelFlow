using System.Text.Json;
using System.Text.Json.Nodes;

namespace ParcelFlow.Maui;

public sealed class NativeSession
{
    public bool IsAuthenticated { get; set; }
    public string? UserId { get; set; }
    public string? DisplayName { get; set; }
    public string? JobTitle { get; set; }
    public string? PersonaKey { get; set; }
    public string? EmployeeId { get; set; }
    public string[] Roles { get; set; } = [];
    public string[] Permissions { get; set; } = [];
    public string[] AvailableWorkspaces { get; set; } = [];
    public string? AuthMode { get; set; }
    public bool IsImpersonating { get; set; }
    public string? ImpersonatorUserId { get; set; }
    public string? ImpersonatorDisplayName { get; set; }
    public string? ImpersonatorPersonaKey { get; set; }
}

public sealed class NativePersona
{
    public string Key { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string? EmployeeId { get; set; }
    public string[] Roles { get; set; } = [];
    public string[] AvailableWorkspaces { get; set; } = [];

    public override string ToString() => DisplayName + " · " + JobTitle;
}

public sealed class NativeListRow
{
    public string Id { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Subtitle { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string Meta { get; init; } = string.Empty;
    public JsonObject Data { get; init; } = [];
}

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

public static class NativeJson
{
    public static string GetText(JsonNode? node, string key, string fallback = "—") =>
        ParcelFlowApiClient.Text((node as JsonObject)?[key], fallback);

    public static string GetText(JsonObject? obj, string key, string fallback = "—") =>
        GetText((JsonNode?)obj, key, fallback);

    public static string FormatDate(string value)
    {
        if (DateTimeOffset.TryParse(value, out var date))
        {
            return date.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
        }

        return value;
    }

    public static string FormatMoney(string value)
    {
        if (decimal.TryParse(value, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var amount))
        {
            return amount.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("pl-PL"));
        }

        return value;
    }

    public static string Flatten(JsonNode? node)
    {
        if (node is null)
        {
            return "—";
        }

        if (node is JsonValue value)
        {
            return ParcelFlowApiClient.Text(value);
        }

        if (node is JsonArray array)
        {
            return array.Count == 0 ? "Brak" : "Pozycji: " + array.Count;
        }

        if (node is JsonObject obj)
        {
            return string.Join(" · ", obj.Select(pair => pair.Key + ": " + ParcelFlowApiClient.Text(pair.Value)));
        }

        return node.ToJsonString();
    }
}

public static class NativeWorkspaces
{
    public static IReadOnlyList<NativeWorkspace> All { get; } =
    [
        new()
        {
            Id = "office", Title = "Biuro",
            Description = "Rejestry, klienci, produkty i pełna nawigacja desktopowa.",
            Route = "//operations/dashboard-section/dashboard",
            AnyOf = ["Orders.Read", "Orders.Create", "Users.Manage"],
        },
        new()
        {
            Id = "packing", Title = "Pakowanie",
            Description = "Kolejka zamówień, kontrola ilości i tworzenie paczek.",
            Route = "//workstations/packing-workstation-section/packing-workstation",
            AnyOf = ["Packages.Pack"],
        },
        new()
        {
            Id = "sorting", Title = "Sortownia",
            Description = "Przypisywanie paczek do stref sortowania.",
            Route = "//workstations/sorting-workstation-section/sorting-workstation",
            AnyOf = ["Sortation.Read", "Sortation.Assign"],
        },
        new()
        {
            Id = "shipping", Title = "Wysyłki",
            Description = "Kolejka gotowych paczek i tworzenie przesyłek.",
            Route = "//workstations/shipping-workstation-section/shipping-workstation",
            AnyOf = ["Shipments.Read", "Shipments.Create"],
        },
        new()
        {
            Id = "supervisor", Title = "Nadzór",
            Description = "Kolejki operacyjne, incydenty i stan sortowni.",
            Route = "//workstations/supervisor-section/supervisor",
            AllOf = ["Reports.Read", "Incidents.Resolve"],
        },
    ];
}
