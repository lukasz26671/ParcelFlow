using System.Security.Claims;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Infrastructure.Persistence;

namespace ParcelFlow.Api.Auth;

public sealed record DemoPersona(
    string Key,
    string Id,
    string DisplayName,
    string JobTitle,
    Guid? EmployeeId,
    IReadOnlyList<string> Roles);

public static class DemoPersonas
{
    public static readonly DemoPersona Packer = new(
        "packer",
        "demo-packer",
        "Anna Kowalska",
        "Pakowacz",
        DemoDataSeeder.EmployeeId,
        [ParcelFlowRoles.Packer]);

    public static readonly DemoPersona Sorter = new(
        "sorter",
        "demo-sorter",
        "Piotr Nowak",
        "Sortownik",
        DemoDataSeeder.EmployeeSorterId,
        [ParcelFlowRoles.Sorter]);

    public static readonly DemoPersona ShippingClerk = new(
        "shipping",
        "demo-shipping",
        "Marta Wiśniewska",
        "Wysyłka",
        DemoDataSeeder.EmployeeShippingId,
        [ParcelFlowRoles.ShippingClerk]);

    public static readonly DemoPersona Supervisor = new(
        "supervisor",
        "demo-supervisor",
        "Tomasz Zieliński",
        "Kierownik zmiany",
        DemoDataSeeder.EmployeeSupervisorId,
        [ParcelFlowRoles.Supervisor]);

    public static readonly DemoPersona Administrator = new(
        "admin",
        "demo-admin",
        "Ewa Adamska",
        "Administrator",
        DemoDataSeeder.EmployeeAdminId,
        [ParcelFlowRoles.Administrator]);

    public static readonly DemoPersona Viewer = new(
        "viewer",
        "demo-viewer",
        "Audytor (tylko odczyt)",
        "Audytor",
        null,
        [ParcelFlowRoles.Viewer]);

    public static IReadOnlyList<DemoPersona> All { get; } =
    [
        Packer,
        Sorter,
        ShippingClerk,
        Supervisor,
        Administrator,
        Viewer,
    ];

    private static readonly Dictionary<string, DemoPersona> ByKey = new(StringComparer.OrdinalIgnoreCase)
    {
        ["packer"] = Packer,
        [ParcelFlowRoles.Packer] = Packer,
        ["sorter"] = Sorter,
        [ParcelFlowRoles.Sorter] = Sorter,
        ["shipping"] = ShippingClerk,
        ["shippingclerk"] = ShippingClerk,
        [ParcelFlowRoles.ShippingClerk] = ShippingClerk,
        ["supervisor"] = Supervisor,
        [ParcelFlowRoles.Supervisor] = Supervisor,
        ["admin"] = Administrator,
        ["administrator"] = Administrator,
        [ParcelFlowRoles.Administrator] = Administrator,
        ["viewer"] = Viewer,
        ["auditor"] = Viewer,
        [ParcelFlowRoles.Viewer] = Viewer,
    };

    public static DemoPersona Default => Administrator;

    public static bool TryResolve(string? key, out DemoPersona persona)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            persona = Default;
            return true;
        }

        return ByKey.TryGetValue(key.Trim(), out persona!);
    }

    public static bool ActorCanImpersonate(DemoPersona actor) =>
        RolePermissionMap.ForRoles(actor.Roles).Contains(Permissions.UsersManage);

    public static ClaimsPrincipal CreatePrincipal(DemoPersona persona, DemoPersona? impersonator = null)
    {
        var permissions = RolePermissionMap.ForRoles(persona.Roles);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, persona.Id),
            new(ClaimTypes.Name, persona.DisplayName),
            new("job_title", persona.JobTitle),
            new("persona_key", persona.Key),
            new("auth_mode", "development-demo"),
        };
        if (persona.EmployeeId is Guid employeeId)
        {
            claims.Add(new Claim("employee_id", employeeId.ToString("D")));
        }

        foreach (var role in persona.Roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        foreach (var permission in permissions)
        {
            claims.Add(new Claim("permission", permission));
        }

        if (impersonator is not null)
        {
            claims.Add(new Claim("is_impersonating", "true"));
            claims.Add(new Claim("impersonator_id", impersonator.Id));
            claims.Add(new Claim("impersonator_name", impersonator.DisplayName));
            claims.Add(new Claim("impersonator_persona_key", impersonator.Key));
        }

        var identity = new ClaimsIdentity(claims, DemoAuthenticationDefaults.Scheme);
        return new ClaimsPrincipal(identity);
    }
}
