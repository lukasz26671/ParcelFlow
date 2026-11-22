# Phase 6 Prompt — .NET MAUI HybridWebView Integration

Read `docs/PROJECT_START_HERE.md`, `docs/ERROR_HANDLING_CONTRACT.md`, `docs/IMPLEMENTATION_ROADMAP.md`, `docs/DEPENDENCY_BASELINE.md`, and `docs/BUILD_STATUS.md`. Precondition: Phase 5 is PASS. Implement **Phase 6 only**.

## Scope

- Configure the MAUI 11 Windows host to load the production Vite build from local packaged assets using `HybridWebView`.
- Add one documented frontend build/copy command that places `dist` assets into the MAUI project's correct `Resources/Raw`/HybridWebView asset location for the installed MAUI 11 template.
- Preserve Vite dev-server workflow so UI development does not require rebuilding the MAUI app after every React change.
- Keep React → REST API direct over HTTP/JSON. Do not proxy API calls via C# or Refit.
- Do not add backend logic or EF Core to MAUI.
- Verify the actual origin reported by `window.location.origin` inside the packaged HybridWebView.
- Configure API CORS for Vite development origin and the verified packaged WebView origin. Do not guess the origin or use `AllowAnyOrigin` as a shortcut.
- Ensure API base URL can be configured for Vite development and packaged desktop mode without committing secrets.
- Add clear run/build instructions.

Use the current .NET MAUI 11 documentation/templates for HybridWebView initialization, JavaScript asset layout, and Windows target framework. Do not carry forward obsolete .NET 9/10 project properties without checking them.

## Build/smoke-test gate

- Build the MAUI Windows target.
- Build frontend and copy assets using the documented command.
- Launch the MAUI app and verify React renders from packaged local assets.
- Verify navigation and a real API health request from the embedded UI.
- Verify at least one ProblemDetails response is presented correctly from MAUI-hosted React.
- Keep Vite browser mode working.

Update `docs/BUILD_STATUS.md` with observed WebView origin, CORS configuration, commands, and results. Stop after Phase 6.
