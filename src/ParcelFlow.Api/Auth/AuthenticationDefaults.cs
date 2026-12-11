namespace ParcelFlow.Api.Auth;

public static class AuthenticationDefaults
{
    public const string Scheme = "ParcelFlow";
    public const string PersonaHeader = "X-ParcelFlow-Demo-Persona";

    /// <summary>Act as. Requires Users.Manage on the user</summary>
    public const string ImpersonateHeader = "X-ParcelFlow-Impersonate";

    /// <summary>Used with SignalR - no headers in signalr
    /// access_token query as persona or persona | impersonate.
    /// </summary>
    public const string SignalRAccessTokenQuery = "access_token";

    /// <summary>always 401 unauthorized used in testing</summary>
    public const string AnonymousPersona = "anonymous";
}
