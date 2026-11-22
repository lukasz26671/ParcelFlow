# AI Bootstrap Prompt — ParcelFlow (Phase 0 + Phase 1 only)

Copy this entire prompt into your AI coding agent while it has access to the repository and terminal.

---

You are acting as a senior .NET solution architect and implementation engineer. Your task is to bootstrap **ParcelFlow**, a .NET MAUI 11 desktop application with React UI and one ASP.NET Core 11 modular-monolith backend.

## Read the source documents first

Read these documents completely before making changes:

- `docs/PROJECT_START_HERE.md`
- `docs/ERROR_HANDLING_CONTRACT.md`
- `docs/IMPLEMENTATION_ROADMAP.md`
- `docs/DEPENDENCY_BASELINE.md`

These documents are authoritative. In case of a conflict, stop and explain it instead of silently choosing a different architecture.

## Critical execution rule

**This prompt authorizes Phase 0 and Phase 1 only. Do not implement Phase 2 or any later phase.**

Do not generate the domain model, SQL Server/EF Core persistence implementation, CQRS, Result, FluentValidation, ProblemDetails, SignalR, complete observability, real CRUD, reports, or business workflows in this run. Those are separate incremental tasks.

## Step 1 — Inspect the repository and environment

1. Inspect the repository before changing anything. Preserve existing user files and code.
2. Run and record:
   - `dotnet --info`
   - `dotnet --list-sdks`
   - `dotnet workload list`
   - Node.js and package manager versions
   - Docker/container runtime availability
3. Verify the installed stable .NET 11 SDK, current .NET MAUI 11 workload/template, Aspire template/CLI, and Windows desktop prerequisites.
4. Check official Microsoft documentation and NuGet for current stable versions of the required skeleton dependencies. Never guess package versions from memory.
5. If .NET 11 SDK is not installed, or only prerelease tooling is available, stop and report exact installation requirements. Do not target .NET 10, .NET 9, or a preview build as a substitute.
6. If MAUI workload/Windows SDK is not available but the .NET 11 SDK is, you may scaffold non-MAUI projects, but mark the MAUI gate `BLOCKED`; do not claim the complete skeleton is buildable.

## Step 2 — Create Phase 1 skeleton only

Create the smallest project skeleton that proves the chosen architecture and compiles.

Required repository files:

- `ParcelFlow.sln`
- `global.json` pinned to the installed stable .NET 11 SDK feature band/patch policy; do not create a pin for an SDK that is not installed.
- `Directory.Build.props` with nullable reference types, implicit usings, and common compiler settings.
- `Directory.Packages.props` with Central Package Management enabled. Add only packages needed for Phase 1 and use verified stable versions.
- `.editorconfig`, `.gitignore`, and root `README.md`.
- Preserve the supplied canonical documents in `docs/`: `PROJECT_START_HERE.md`, `ERROR_HANDLING_CONTRACT.md`, `IMPLEMENTATION_ROADMAP.md`, and `BUILD_STATUS.md`. Do not replace their contents with generated summaries.

Required projects/folders:

```text
src/
├── ParcelFlow.AppHost/
├── ParcelFlow.ServiceDefaults/
├── ParcelFlow.Domain/
├── ParcelFlow.Application/
├── ParcelFlow.Infrastructure/
├── ParcelFlow.Api/
├── ParcelFlow.Maui/
└── ParcelFlow.Web/
tests/
├── ParcelFlow.UnitTests/
└── ParcelFlow.IntegrationTests/
```

Use current official .NET/Aspire/MAUI templates where practical. Keep project references aligned with `docs/PROJECT_START_HERE.md`:

- Domain has no infrastructure/UI dependency.
- Application references Domain only at this stage.
- Infrastructure references Application and Domain, but remains a placeholder in Phase 1.
- API references Application, Infrastructure, and ServiceDefaults.
- AppHost orchestrates the single API only in Phase 1.
- MAUI is a real .NET MAUI 11 Windows desktop project.
- Web is an independent React + TypeScript + Vite project.
- Unit tests cover Domain/Application behavior; integration tests reference the API and cover cross-boundary behavior.

Minimal implementation allowed in Phase 1:

- API: a simple `/health/live` endpoint and service-defaults registration.
- AppHost: starts the API and exposes the Aspire dashboard. Do not add SQL Server until Phase 2.
- ServiceDefaults: use the generated current stable Aspire defaults where applicable; keep telemetry setup minimal and compilable.
- MAUI: a minimal window/page containing MAUI `HybridWebView` and a local static placeholder page. Follow current .NET MAUI 11 documentation/template patterns rather than inventing project properties or asset paths.
- Web: a minimal React + TypeScript + Vite screen with a visible ParcelFlow placeholder. No full shadcn setup or business feature screens yet.
- Test projects: minimal test projects that compile and contain a smoke test only if this can be done without future-phase abstractions.

## Dependency and architecture exclusions

Do not add any of the following in Phase 1:

- SQLite, EF Core InMemory, or any database provider.
- OneOf or any external Result/Union package.
- MediatR.
- FluentValidation.
- gRPC or gRPC-Web.
- Microservice projects.
- Kafka, RabbitMQ, Redis, Kubernetes, or a message broker.
- Full ProblemDetails/exception/error UX implementation.
- SignalR.
- Business entities, migrations, seed data, CRUD pages, reports, or domain workflows.

The final architecture is one ASP.NET Core API process and one Microsoft SQL Server database. SQL Server integration starts in Phase 2; do not insert SQLite as a temporary application database.

## Phase 1 build gates

Run real commands and capture exit codes/output:

1. `dotnet restore ParcelFlow.sln`
2. `dotnet build ParcelFlow.sln --no-restore`
3. Build the MAUI project explicitly using the Windows TFM generated by the installed .NET MAUI 11 template.
4. Install Web dependencies using the selected package manager and lockfile.
5. Run Web type-check/lint scripts if created, and `build`.
6. Run `dotnet test ParcelFlow.sln --no-build` if test projects contain executable tests.
7. Run AppHost and verify the minimal API becomes healthy and the Aspire dashboard starts, if the environment supports it.

If a gate is blocked by a missing workload, Docker, Windows SDK, package restore, or external prerequisite, report the exact command and error. Do not mark it passed.

## Incremental engineering rules

- Make the minimum change required for the current phase.
- Build the affected project immediately after scaffolding it.
- Do not create future-phase classes merely to make the folder tree look complete.
- Do not add speculative abstractions.
- Do not suppress compiler warnings without explaining why.
- Use async APIs and cancellation tokens when applicable.
- Never create or commit secrets.
- Do not create Git commits unless the user explicitly asks.
- Update `docs/BUILD_STATUS.md` with environment findings, created projects, package versions, commands, exit codes, test results, known blockers, and the next allowed phase.

## Stop condition and final response

Stop immediately after Phase 1. Do not continue to SQL Server, EF Core schema, CQRS, error handling, React feature UI, or business workflows.

Report:

1. Projects/files created.
2. Exact stable SDK/workload/package versions selected.
3. Exact build/test commands run and whether each passed.
4. Any blocked gates and how to unblock them.
5. Confirmation that no Phase 2+ implementation was started.
6. The next prompt to use: `prompts/PHASE_02_SQL_SERVER_EF_CORE.md`.
