namespace ParcelFlow.Maui.Models;

public sealed class Session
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
