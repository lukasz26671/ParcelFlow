namespace ParcelFlow.Application.Authorization;

public static class ParcelFlowRoles
{
    public const string Packer = "Packer";
    public const string Sorter = "Sorter";
    public const string ShippingClerk = "ShippingClerk";
    public const string Supervisor = "Supervisor";
    public const string Administrator = "Administrator";
    public const string Viewer = "Viewer";

    public static IReadOnlyList<string> All { get; } =
    [
        Packer,
        Sorter,
        ShippingClerk,
        Supervisor,
        Administrator,
        Viewer,
    ];
}
