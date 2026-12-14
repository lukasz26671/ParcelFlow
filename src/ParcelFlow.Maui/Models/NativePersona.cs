namespace ParcelFlow.Maui;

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
