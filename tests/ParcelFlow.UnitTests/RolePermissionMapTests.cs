using ParcelFlow.Application.Authorization;

namespace ParcelFlow.UnitTests;

public sealed class RolePermissionMapTests
{
    [Fact]
    public void Packer_has_pack_and_incident_create_but_not_reports()
    {
        var permissions = RolePermissionMap.ForRole(ParcelFlowRoles.Packer);

        Assert.Contains(Permissions.PackagesPack, permissions);
        Assert.Contains(Permissions.IncidentsCreate, permissions);
        Assert.DoesNotContain(Permissions.ReportsRead, permissions);
        Assert.DoesNotContain(Permissions.UsersManage, permissions);
    }

    [Fact]
    public void Administrator_has_all_permissions()
    {
        var permissions = RolePermissionMap.ForRole(ParcelFlowRoles.Administrator);

        Assert.Equal(Permissions.All.Count, permissions.Count);
        foreach (var permission in Permissions.All)
        {
            Assert.Contains(permission, permissions);
        }
    }

    [Fact]
    public void Shipments_simulate_is_supervisor_and_admin_only()
    {
        Assert.Contains(
            Permissions.ShipmentsSimulate,
            RolePermissionMap.ForRole(ParcelFlowRoles.Supervisor));
        Assert.Contains(
            Permissions.ShipmentsSimulate,
            RolePermissionMap.ForRole(ParcelFlowRoles.Administrator));
        Assert.DoesNotContain(
            Permissions.ShipmentsSimulate,
            RolePermissionMap.ForRole(ParcelFlowRoles.ShippingClerk));
        Assert.DoesNotContain(
            Permissions.ShipmentsSimulate,
            RolePermissionMap.ForRole(ParcelFlowRoles.Packer));
    }

    [Fact]
    public void Multiple_roles_union_permissions()
    {
        var permissions = RolePermissionMap.ForRoles(
        [
            ParcelFlowRoles.Packer,
            ParcelFlowRoles.Sorter,
        ]);

        Assert.Contains(Permissions.PackagesPack, permissions);
        Assert.Contains(Permissions.SortationAssign, permissions);
    }

    [Fact]
    public void Packer_workspace_includes_packing_not_office_admin()
    {
        var permissions = RolePermissionMap.ForRole(ParcelFlowRoles.Packer);
        var workspaces = Workspaces.ResolveAvailable(permissions);

        Assert.Contains(Workspaces.Packing, workspaces);
        Assert.DoesNotContain(Workspaces.Office, workspaces);
        Assert.DoesNotContain(Workspaces.Supervisor, workspaces);
    }

    [Fact]
    public void Supervisor_workspace_requires_reports_and_incident_resolve()
    {
        var supervisor = Workspaces.ResolveAvailable(RolePermissionMap.ForRole(ParcelFlowRoles.Supervisor));
        Assert.Contains(Workspaces.Supervisor, supervisor);
        Assert.Contains(Workspaces.Packing, supervisor);

        var viewer = Workspaces.ResolveAvailable(RolePermissionMap.ForRole(ParcelFlowRoles.Viewer));
        Assert.DoesNotContain(Workspaces.Supervisor, viewer);
        Assert.DoesNotContain(Workspaces.Packing, viewer);
    }

    [Fact]
    public void Unknown_role_yields_empty_permissions()
    {
        Assert.Empty(RolePermissionMap.ForRole("NotARealRole"));
    }
}
