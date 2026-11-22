# ParcelFlow — Incremental Implementation Roadmap

This roadmap is mandatory for AI coding agents. It prevents a large, unverified one-shot code generation.

## Operating model

- One phase per agent run.
- Each phase starts from a known-green previous phase.
- Every phase ends with a build/test gate and an update to `docs/BUILD_STATUS.md`.
- Do not start a later phase in the same run.
- Keep changes focused; do not implement future features early.
- Use the package manager and stable dependency versions selected after compatibility checks.
- Do not claim a command passed unless it was executed and returned exit code 0.

## Phase map

| Phase | Scope | Required green gate |
|---|---|---|
| 0 | Environment and dependency preflight, no implementation | Toolchain and compatibility report written |
| 1 | Solution and project skeleton | .NET projects, MAUI shell, and Vite app build |
| 2 | SQL Server + EF Core infrastructure | API connects to one SQL Server database through Aspire and standalone config |
| 3 | CQRS + native Result union + FluentValidation | Unit tests for dispatcher, result cases, and validation |
| 4 | ProblemDetails + global exception handling + observability | API integration tests and Aspire telemetry verified |
| 5 | React UI foundation + unified frontend error UX | Typecheck, lint, test, and production frontend build |
| 6 | MAUI HybridWebView + bundled React app | Windows MAUI app loads the packaged frontend and calls API |
| 7 | Full relational domain schema + migration + demo seed | SQL Server migration creates required tables/relationships |
| 8 | First complete business vertical slice | API, SQL Server, React, MAUI, Result, validation, and ProblemDetails work end-to-end |
| 9 | Lab I–II UI polish + second basic business view | Routing, layout ≥5, homepage ≥8, nav menu, Orders + Customers/Products |
| 10 | Six rich business form views (Lab III–IV) | Orders, Customers, Products, Packing, Shipments, Exceptions (or documented swap) |
| 11 | Reports + filtering/sorting + five technical extras (Lab V) | Four reports, table filters/sorts, five distinct extras |

---

## Phase 0 — Environment and compatibility preflight

**Do not change source code in this phase.**

Inspect and report:

- `dotnet --info`, `dotnet --list-sdks`, `dotnet workload list`.
- Stable .NET 11 SDK and .NET MAUI 11 workload/template availability.
- Aspire templates/CLI and stable package compatibility with .NET 11.
- Stable EF Core 11 and `Microsoft.EntityFrameworkCore.SqlServer` provider compatibility.
- Node.js and chosen package manager versions.
- Docker Desktop/container runtime availability, or an existing SQL Server instance.
- Windows target/Windows App SDK requirements for the current MAUI template.

Read `docs/DEPENDENCY_BASELINE.md`, then check current official Microsoft docs and NuGet package pages for all versions. Do not assume EF Core, MAUI, Aspire, or provider patch versions based on old templates. Do not use preview/RC packages. If a required stable package is not available for .NET 11, stop and report the blocker; do not silently downgrade or substitute SQLite.

**Deliverable:** write `docs/BUILD_STATUS.md` with environment findings, verified stable package versions, prerequisites, and the intended project target frameworks. No application implementation yet.

## Phase 1 — Buildable repository skeleton

**Only scaffold. No domain entities, business workflows, full CRUD, or full error framework yet.**

Create:

- `ParcelFlow.sln`, `global.json`, `Directory.Build.props`, `Directory.Packages.props`, `.editorconfig`, `.gitignore`, and a concise root README.
- Projects: AppHost, ServiceDefaults, Domain, Application, Infrastructure, API, MAUI Windows host, and React/Vite frontend.
- Test projects for Domain, Application, and API integration tests.
- Correct project references and dependency boundaries.
- A minimal API endpoint such as `/health/live`.
- An empty/minimal SQL Server-ready Infrastructure project, but do not implement the full schema yet.
- A MAUI window containing `HybridWebView` and a minimal local HTML placeholder, using current official MAUI 11 guidance.
- A minimal Vite React page that builds successfully.
- Aspire AppHost that starts the API only. SQL Server orchestration is Phase 2.
- An initial `docs/BUILD_STATUS.md` checklist and exact run commands.

Do not add OneOf, MediatR, FluentValidation, SignalR, domain tables, or the complete shadcn component set in Phase 1.

**Acceptance:**

- `dotnet restore ParcelFlow.sln` succeeds.
- `dotnet build ParcelFlow.sln --no-restore` succeeds where all declared workloads are installed. If the MAUI workload is unavailable, separately build all non-MAUI projects and report the MAUI blocker; do not claim the entire solution passed.
- `dotnet build src/ParcelFlow.Maui/ParcelFlow.Maui.csproj -f <declared-windows-tfm>` succeeds when MAUI workload/Windows SDK are available.
- The Web frontend dependency installation and production build succeed.
- AppHost starts the minimal API and Aspire dashboard.
- No business model or future-phase feature has been generated.

Stop after Phase 1.

## Phase 2 — SQL Server and EF Core infrastructure

Implement one SQL Server database, not a database per feature/module.

- Add the official Aspire SQL Server hosting package to AppHost.
- Add exactly one SQL Server resource and one `ParcelFlow` database.
- Configure `WithDataVolume()` and `WithPersistentLifetime()` for the local SQL Server container where supported by the selected stable Aspire version.
- Reference the database from the API and ensure database readiness ordering.
- Add `Microsoft.EntityFrameworkCore.SqlServer` and matching EF Core 11 packages.
- Add `ParcelFlowDbContext` and DI registration using `UseSqlServer` and the `ConnectionStrings:ParcelFlow` key.
- Ensure Aspire-injected connection strings and external SQL Server/User Secrets configuration both work.
- Add a DB readiness check that calls `CanConnectAsync` and reports dependency health accurately.
- Add EF design tooling centrally for migrations.
- Do not create domain tables before Phase 7. Do not use `EnsureCreated`.
- Do not use EF Core InMemory as a substitute for SQL Server integration behavior.

**Acceptance:** AppHost starts API + SQL Server; DB readiness passes; API can execute a harmless SQL Server query; connection secrets are not committed; solution and tests remain green.

## Phase 3 — CQRS, native Result union, and FluentValidation

Implement project-owned abstractions only:

```csharp
public union Result<TValue, TError>(TValue, TError);
```

Handlers use `Result<TResponse, Error>`. `Error` is a typed record with stable code, safe description, error kind, and optional validation error dictionary.

Add:

- `ICommand<TResponse>` / `IQuery<TResponse>`.
- Command/query handler interfaces.
- Small DI-based command/query dispatchers.
- A small asynchronous validation component using `IValidator<TRequest>`.
- FluentValidation core package only.
- Conversion of validation failures into `ErrorKind.Validation` and field-keyed messages.
- Tests for implicit success/error conversions and exhaustive pattern matching; command/query dispatch; validators; cancellation.

No OneOf, no MediatR, no reflection-heavy mediator clone, no `FluentValidation.AspNetCore`.

**Acceptance:** Domain and Application builds/tests pass; a sample test handler returns both success and error cases; validation failures are returned as errors rather than thrown exceptions.

## Phase 4 — HTTP error mapping, ProblemDetails, and observability

Backend error handling:

- `AddProblemDetails`, `IExceptionHandler`, `UseExceptionHandler`.
- One centralized generic Result-to-HTTP mapper.
- RFC 9457 Problem Details with `code`, `traceId`, and optional `errors` extension.
- Safe generic 500 responses; full exceptions only in structured logs.
- Tests for 404, 409, 422, malformed request 400 where feasible, and unexpected 500.

Observability:

- Complete ServiceDefaults OpenTelemetry for ASP.NET Core, HTTP client where used, runtime/process metrics, structured logging, and health checks.
- Verify traces/logs/metrics in Aspire Dashboard.
- Add optional Azure Monitor OpenTelemetry export using `APPLICATIONINSIGHTS_CONNECTION_STRING` and the currently supported Azure Monitor package.
- Do not initialize multiple OpenTelemetry distributions or duplicate exporters.
- Ensure the same trace ID can be located from a ProblemDetails response and the trace/log view.

SignalR can remain a later phase; do not add it solely to prove telemetry.

**Acceptance:** API integration tests pass; Aspire dashboard receives telemetry; optional Azure Monitor path is configuration-only and does not require committing secrets.

## Phase 5 — React foundation and global error UX

Create the real frontend using current stable React, TypeScript, and Vite.

- Configure shadcn/ui with one supported primitive system, Tailwind CSS, theme tokens, and a reusable app shell.
- Add sidebar/topbar/navigation placeholders for all ParcelFlow areas.
- Add TanStack Router, TanStack Query, TanStack Table, React Hook Form, Zod, Recharts, Lucide React, Sonner, and `react-error-boundary` as justified.
- Implement typed ProblemDetails parser and `ApiProblemError` / `ApiNetworkError` normalization.
- Configure `QueryCache`/`MutationCache` global error handling and one error presenter.
- Add toast, contextual Alert, diagnostic AlertDialog/Sheet, trace-ID copy, and form-field error mapping.
- Add `suppressGlobalError` metadata to prevent duplicate toast/inline errors.
- Keep UI copy in Polish and error codes language-neutral.
- Use mock placeholders only where an API feature is not yet implemented; label mock data clearly.

**Acceptance:** frontend install, typecheck, lint, unit tests, and production build pass. API problem parsing and validation field mapping are tested.

## Phase 6 — MAUI HybridWebView integration

- Configure MAUI Windows host to load the production Vite build from packaged local assets.
- Add one documented frontend build/copy script that places assets into the MAUI project's appropriate `Resources/Raw` location.
- Keep Vite dev-server mode for frontend development.
- React continues to call REST API directly; the C# bridge is not used as an HTTP proxy.
- Verify actual `window.location.origin` from the packaged HybridWebView and configure the API CORS policy based on that observed origin plus Vite dev origin.
- Do not guess a HybridWebView origin or use wildcard CORS.
- Add a documented setting for the API base URL in Vite dev and packaged mode.
- Smoke-test navigation, static assets, API request, and error presentation from the packaged Windows desktop app.

**Acceptance:** MAUI Windows project builds, opens, renders React assets, and can call API; Vite browser mode also works.

## Phase 7 — Domain model, SQL Server migration, and demo data

Implement the initial 16-table model from `PROJECT_START_HERE.md` with explicit PK/FK relationships, indexes, delete behavior, decimal precision, required/optional fields, and check constraints where appropriate.

- Keep the 6 independent/reference tables and 10 FK-bearing tables as the planned target.
- Generate an EF Core migration for SQL Server.
- Apply migration to an empty SQL Server database.
- Verify schema with SQL Server metadata or generated migration output.
- Add a small coherent demo dataset through a deterministic seed mechanism.
- Do not seed in a way that duplicates data on every startup.
- Test important relationship and delete constraints against SQL Server.

**Acceptance:** A fresh database can be created from migrations; at least 8 tables and 4 FK-bearing tables are verifiably present; seed is repeatable/idempotent; no SQLite provider or InMemory substitute is used.

## Phase 8 — First end-to-end business vertical slice

Choose one vertical slice that proves the complete architecture. Recommended: Customer + Product reference data and Create Order with OrderItems, or a simpler `CreatePackage` flow if prerequisites are ready.

Must include:

- Minimal API endpoint.
- CQRS command/query and handler.
- FluentValidation validator.
- `Result<T, Error>` success and at least one expected failure path.
- EF Core SQL Server persistence and transaction where necessary.
- Result-to-ProblemDetails mapping.
- React form/list/query integration.
- One UI error state that demonstrates code and trace ID.
- Automated tests.

**Acceptance:** A user can perform the operation in the React UI (Vite and MAUI-hosted), data is persisted in SQL Server, and both success and expected failure behaviors are demonstrable.

## Phase 9 — Lab I–II UI polish + second basic business view

Score the UI rubric items before more CRUD. Prompt: `prompts/PHASE_09_LAB_UI_AND_BASIC_VIEWS.md`. Details: `docs/LAB_GRADING_MAP.md`.

Must include:

- Routing polish (all real views reachable; active nav state).
- Layout with ≥5 distinct shell elements.
- Homepage/dashboard with ≥8 concrete UI elements (control-tower, not placeholders).
- Professional menu covering every implemented view.
- Second basic business view (Customers or Products) alongside Orders from Phase 8.
- Combobox for FK picks; community shadcn OK if stack-compatible.

**Acceptance:** Lab I–II rubric items are demonstrable in Vite and MAUI-hosted React against SQL Server.

## Phase 10 — Six rich business form views (Lab III–IV)

Prompt: `prompts/PHASE_10_SIX_BUSINESS_FORMS.md`.

Deliver six rozbudowane formularze: Orders (expanded), Customers, Products, Packing/Packages, Shipments, Exceptions. Each uses CQRS + FluentValidation + Combobox/modals for relations + ProblemDetails UX. Implement in small verified groups.

**Acceptance:** Six forms create/persist meaningful business data; related names shown; demo script exists for Labs III–IV.

## Phase 11 — Reports, filtering/sorting, five extras (Lab V)

Prompt: `prompts/PHASE_11_REPORTS_AND_EXTRAS.md`.

- Server-side filtering/sorting/pagination on main lists.
- Four LINQ/EF reports over persisted data.
- **Five** technically distinct extras (recommended: SignalR, PDF+QR/barcode, CSV, audit history, conveyor simulator).

**Acceptance:** Lab V checklist green; report numbers match SQL; each extra can be explained orally.

---

## Standard regression gates

Run the relevant subset after every phase and the complete checks at the end of each phase:

```powershell
# .NET
 dotnet restore ParcelFlow.sln
 dotnet build ParcelFlow.sln --no-restore
 dotnet test ParcelFlow.sln --no-build

# Frontend (adjust only if the selected package manager differs)
 Push-Location src/ParcelFlow.Web
 pnpm install --frozen-lockfile
 pnpm run typecheck
 pnpm run lint
 # Run only when a test script exists in package.json
 pnpm run test
 pnpm run build
 Pop-Location

# MAUI Windows target (use the exact TFM emitted by the installed .NET MAUI 11 template)
 dotnet build src/ParcelFlow.Maui/ParcelFlow.Maui.csproj -f <windows-tfm>
```

Do not blindly run a command that does not exist in `package.json`; inspect available scripts and record the actual commands. If a workload-specific MAUI build cannot run on the current machine, report that gate as blocked rather than passed.

## Required BUILD_STATUS.md format

Maintain a table similar to:

| Phase | Status | Date | Build/test summary | Notes |
|---|---|---|---|---|
| 0 | PASS/BLOCKED | YYYY-MM-DD | Compatibility audit | SDKs, workloads, package versions |
| 1 | NOT STARTED | | | |

For each completed phase also record exact commands, exit codes, tests executed, known limitations, and the next allowed phase. Never mark a phase PASS based only on code inspection.
