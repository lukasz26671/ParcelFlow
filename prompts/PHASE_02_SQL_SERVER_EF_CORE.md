# Phase 2 Prompt — SQL Server + EF Core

Read `docs/PROJECT_START_HERE.md`, `docs/IMPLEMENTATION_ROADMAP.md`, `docs/ERROR_HANDLING_CONTRACT.md`, and `docs/BUILD_STATUS.md`.

Precondition: Phase 1 must be marked PASS. Implement **Phase 2 only**. Do not begin CQRS, validation, ProblemDetails, React feature UI, or domain schema.

## Scope

1. Add the official stable Aspire SQL Server hosting integration to `ParcelFlow.AppHost`.
2. Model exactly one SQL Server resource and one database named `ParcelFlow`.
3. Configure both `WithDataVolume()` and `WithPersistentLifetime()` for local SQL Server container data where the selected Aspire version supports these APIs.
4. Add the database reference to the one API project and configure the API to wait for database readiness using the current Aspire API.
5. Add the official EF Core SQL Server provider and matching EF Core 11 packages. Verify all exact stable versions against official docs/NuGet before selecting them. Use Central Package Management.
6. Add a minimal `ParcelFlowDbContext` and register it in API DI using `ConnectionStrings:ParcelFlow` and `UseSqlServer`.
7. Support both Aspire-provided connection configuration and an externally supplied SQL Server connection string via User Secrets/environment variables.
8. Add a database readiness health check that uses `CanConnectAsync` with cancellation.
9. Add EF design tooling with appropriate `PrivateAssets` settings for migrations.
10. Document local SQL Server container prerequisites and the external SQL Server/Azure SQL alternative.

## Constraints

- SQL Server is the only application database.
- No SQLite, InMemory provider, or temporary database switch.
- Do not create domain entities/tables yet.
- Do not call `EnsureCreated`.
- Do not hardcode credentials or commit real connection strings.
- Do not add repositories or CQRS before Phase 3.
- Do not split the database by module.

## Build gate

- Restore and build the solution.
- Run AppHost and verify that SQL Server and API resources start.
- Verify the database readiness endpoint/health check succeeds.
- Verify a harmless database connection/query.
- Verify standalone API configuration against a local/external SQL Server connection string if available; if not, document it as an unverified alternative, not a passed test.
- Run all existing tests.
- Update `docs/BUILD_STATUS.md` with package versions, commands, exit codes, and results.

Stop after Phase 2 and report the exact state. Do not continue to Phase 3.
