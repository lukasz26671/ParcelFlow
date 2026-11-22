# Phase 8 Prompt — First End-to-End Business Vertical Slice

Read `docs/PROJECT_START_HERE.md`, `docs/ERROR_HANDLING_CONTRACT.md`, `docs/IMPLEMENTATION_ROADMAP.md`, `docs/DEPENDENCY_BASELINE.md`, and `docs/BUILD_STATUS.md`. Precondition: Phase 7 is PASS. Implement **one vertical slice only**.

Recommended slice: create and view an Order with OrderItems for an existing Customer and Products. If the schema/requirements make another slice smaller, propose it first and explain why.

The slice must include:

1. Minimal API endpoint grouped under the relevant feature.
2. CQRS command/query contracts, handlers, and dispatcher.
3. FluentValidation validator executed asynchronously.
4. `Result<TValue, Error>` success and at least one expected error case.
5. EF Core SQL Server persistence and transaction where multiple records must commit atomically.
6. Central Result-to-ProblemDetails mapping.
7. React list/query and create form, with Zod for client UX and server validation as authoritative.
8. Inline ProblemDetails field error mapping plus one conflict/not-found presentation.
9. Tests at Application and API integration levels.
10. A short manual demo script for the laboratory presentation.

Do not expand into full CRUD for all tables. Do not implement reports or additional features in this phase.

## Build gate

Prove the operation works through Vite React against the API and SQL Server. Also prove it works in MAUI-hosted React if the Phase 6 smoke test is already green. Verify persisted rows in SQL Server and expected ProblemDetails errors. Run all existing regression checks. Update `docs/BUILD_STATUS.md` and stop.
