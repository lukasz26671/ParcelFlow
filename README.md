# ParcelFlow

**.NET MAUI 11** (Windows HybridWebView) + **React** UI + **ASP.NET Core 11** modular monolith, orchestrated locally with **.NET Aspire** and **SQL Server**.

Demo auth is **Development-only** (persona headers / permission claims). Production would plug JWT/OIDC into the same permission model.

Lecturer defense notes: `docs/LECTURER_DEFENSE_AUDIT.md`. Course/architecture source of truth: `docs/PROJECT_START_HERE.md`.

---

## Starter pack history

This repository began as a staged implementation pack for **ParcelFlow**. The sections below retain the original phase-driven workflow.

## Read these files first

1. `docs/PROJECT_START_HERE.md` — canonical product, architecture, domain, and course requirements.
2. `docs/ERROR_HANDLING_CONTRACT.md` — the backend-to-frontend error contract.
3. `docs/IMPLEMENTATION_ROADMAP.md` — ordered phases, build gates, and completion criteria.
4. `docs/DEPENDENCY_BASELINE.md` — versions verified as a starting snapshot on 20 November 2026; re-check before use.
5. `AI_BOOTSTRAP_PROMPT.md` — the first prompt. It deliberately creates **only the initial skeleton**.
6. `docs/BUILD_STATUS.md` — ready-to-use phase status checklist; update it after every phase.

Phase prompts are under `prompts/`. Use exactly one phase prompt per AI coding session/iteration.

## How to use the pack

1. Copy the contents of this pack into the root of a new repository or merge its files into the existing repository without overwriting existing work.
2. Ask the coding agent to read all canonical documents.
3. Run `AI_BOOTSTRAP_PROMPT.md`. The agent must complete environment preflight and Phase 1 only, then stop.
4. Review the created files and the reported build results.
5. After Phase 1 is green, run `prompts/PHASE_02_SQL_SERVER_EF_CORE.md`, then continue in numerical order.
6. Do not ask the agent to implement multiple later phases in one pass. Each phase is designed to leave the repository in a buildable state.

## Incremental delivery rule

A phase is complete only when:

- its scope is implemented;
- its own acceptance criteria pass;
- the affected project builds/tests pass;
- the solution-wide regression checks pass where applicable;
- `docs/BUILD_STATUS.md` is updated with the exact commands and results;
- no work from the next phase has been started.

If a gate fails, the agent must fix the current phase or report the exact blocker. It must not continue and hide the failure inside a larger change.

## Architecture at a glance

- .NET MAUI 11 is the required Windows desktop host.
- MAUI hosts locally built React content through `HybridWebView`.
- React + TypeScript + Vite + shadcn/ui is the UI.
- React calls one ASP.NET Core 11 REST API directly.
- The backend is one modular monolith, not microservices.
- One Microsoft SQL Server database is accessed through EF Core 11 and LINQ.
- CQRS and dispatch are implemented in-house; no MediatR.
- `Result<TValue, TError>` is a native C# union with `TValue` and `Error` as its two cases; no OneOf.
- FluentValidation is invoked asynchronously by the project-owned dispatch layer.
- Expected failures map centrally to RFC 9457 Problem Details; unexpected exceptions go through global exception handling.
- .NET Aspire and OpenTelemetry provide local observability; Azure Application Insights is an optional exporter.
- REST is used for request/response; SignalR is used for operational push updates. No gRPC.

## Important environment note

The recommended local development topology uses Aspire to start the API and one SQL Server container with a persistent data volume. Docker Desktop or another compatible container runtime is therefore required for that workflow. An existing SQL Server instance can be used instead by supplying `ConnectionStrings:ParcelFlow` securely.

No real credentials, Azure connection strings, or secrets belong in this package or source control.

## Local run (Phase 2+)

```powershell
dotnet restore ParcelFlow.sln
dotnet build ParcelFlow.sln --no-restore
dotnet run --project src/ParcelFlow.AppHost
```

AppHost starts the API and one SQL Server container. Docker Desktop (or another
compatible container runtime) is required for that workflow. Data persists via
an Aspire data volume and a persistent container lifetime.

### External SQL Server / SQL Express / Azure SQL alternative

Without Aspire SQL Server, set `ConnectionStrings:ParcelFlow` via User Secrets
or environment variable `ConnectionStrings__ParcelFlow`. Do not commit real
credentials.

Local SQL Express (Windows auth) example:

```powershell
dotnet user-secrets set "ConnectionStrings:ParcelFlow" "Server=.\SQLEXPRESS;Database=ParcelFlow;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True" --project src/ParcelFlow.Api
dotnet ef database update --project src/ParcelFlow.Infrastructure --startup-project src/ParcelFlow.Infrastructure
```

Schema integration tests also accept that connection string (or `PARCELFLOW_SQL_*` parts):

```powershell
$env:ConnectionStrings__ParcelFlow = "Server=.\SQLEXPRESS;Database=ParcelFlow;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True"
dotnet test tests/ParcelFlow.IntegrationTests --filter FullyQualifiedName~SchemaTests
```

### Optional Azure Monitor export

Local Aspire/OTLP export is the default. To send telemetry to Azure Application
Insights instead, set `APPLICATIONINSIGHTS_CONNECTION_STRING` (User Secrets or
environment). When that value is present, ServiceDefaults enables
`Azure.Monitor.OpenTelemetry.AspNetCore` and skips the OTLP exporter so only one
pipeline is active. Leave it unset for local Aspire dashboard telemetry.

### Frontend (Vite + React)

With Aspire AppHost running, copy `src/ParcelFlow.Web/.env.example` to
`.env` and set `VITE_API_BASE_URL` to the API HTTPS URL from
`aspire describe api` (commonly `https://localhost:7183`).

```powershell
Push-Location src/ParcelFlow.Web
Copy-Item .env.example .env
npm ci
npm run dev
# other gates:
npm run typecheck
npm run lint
npm test
npm run build
Pop-Location
```

The Vite app calls the ASP.NET Core API directly over HTTP/JSON. Trust the
local HTTPS development certificate if the browser blocks requests. Do not
hardcode production hosts or secrets in source.

### MAUI HybridWebView (packaged React)

MAUI does **not** hot-reload Vite. `HybridWebView` loads a **packaged** copy from
`src/ParcelFlow.Maui/Resources/Raw/wwwroot` (`HybridRoot=wwwroot`, generated and
git-ignored; a fresh clone gets it on the first MAUI or `build:maui` build). Building or
running the MAUI project automatically runs `npm run build:maui` first, and Debug
uses **unpackaged** Windows (`WindowsPackageType=None`) so Rider does not reuse a
stale MSIX AppX `wwwroot` at the same `ApplicationVersion`.

In Rider: run **`ParcelFlow.Maui Windows Machine`** (Launch Settings →
`commandName: Project`). Do **not** use the Rider **UWP** / **MSIX** run
configurations — those load a stale `bin/.../AppX` payload instead of the
fresh HybridWebView `wwwroot`.

Each MAUI build (1) runs `npm run build:maui`, (2) mirrors
`Resources/Raw/wwwroot` into `bin/.../wwwroot`, and (3) Debug startup deletes
`*.exe.WebView2` so WebView2 cannot keep an old Vite bundle in its disk cache.
In the build log look for `assets/index-….js` — that hash must match the UI you see.

```powershell
dotnet build src/ParcelFlow.Maui/ParcelFlow.Maui.csproj -f net11.0-windows10.0.19041.0
dotnet run --project src/ParcelFlow.Maui/ParcelFlow.Maui.csproj -f net11.0-windows10.0.19041.0
```

Do **not** use `dotnet run --no-build` if you expect a fresh UI — that skips the
React packaging target.

Manual packaging (same as the MSBuild target):

```powershell
Push-Location src/ParcelFlow.Web
npm run build:maui
Pop-Location
```

Skip auto-packaging when you already built web assets: `-p:SkipMauiWebBuild=true`.

That command uses `.env.maui` (`VITE_API_BASE_URL`) and copies `dist/**` to
`src/ParcelFlow.Maui/Resources/Raw/wwwroot`.

Observed packaged HybridWebView origin on Windows: `https://0.0.0.1`.
API CORS allows that origin plus Vite `http://localhost:5173` /
`http://127.0.0.1:5173`. Keep using `npm run dev` for day-to-day React work in
the browser; use MAUI when you need the desktop host.

The MAUI host targets `net11.0-windows10.0.19041.0` (packaged MSIX) and needs
the .NET MAUI Windows workload plus Windows Developer Mode to run.
