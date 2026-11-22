namespace ParcelFlow.Api.Auth;

public static class DemoAuthenticationDefaults
{
    public const string Scheme = "ParcelFlowDemo";
    public const string PersonaHeader = "X-ParcelFlow-Demo-Persona";
    /// <summary>Admin-only: act as another demo persona. Requires Users.Manage on the real actor.</summary>
    public const string ImpersonateHeader = "X-ParcelFlow-Impersonate";
    /// <summary>
    /// SignalR browser WebSockets cannot send custom headers. Client sends
    /// <c>access_token</c> query as <c>persona</c> or <c>persona|impersonate</c>.
    /// </summary>
    public const string SignalRAccessTokenQuery = "access_token";
    /// <summary>Forces unauthenticated request in Development (for 401 tests).</summary>
    public const string AnonymousPersona = "anonymous";
}
