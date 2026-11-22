# Phase 5 Prompt — React + shadcn/ui Foundation and Unified Error UX

Read `docs/PROJECT_START_HERE.md`, `docs/ERROR_HANDLING_CONTRACT.md`, `docs/IMPLEMENTATION_ROADMAP.md`, `docs/DEPENDENCY_BASELINE.md`, and `docs/BUILD_STATUS.md`. Precondition: Phase 4 is PASS. Implement **Phase 5 only**.

## Frontend foundation

Create a desktop-first React + TypeScript + Vite application using current stable versions. Configure shadcn/ui using the current official setup and one consistent primitive implementation. Use Tailwind CSS and a reusable theme token system.

Add and configure, where useful:

- TanStack Router.
- TanStack Query.
- TanStack Table.
- React Hook Form + Zod.
- Recharts.
- Lucide React.
- Sonner (shadcn/ui Sonner component).
- `react-error-boundary`.

Create a polished application shell with sidebar, top bar, dashboard placeholder and placeholder routes for the major ParcelFlow areas. Do not implement full CRUD or business workflows in this phase.

## Unified frontend error system

Implement `docs/ERROR_HANDLING_CONTRACT.md`:

- Typed ProblemDetails interface.
- Shared fetch-based API client that understands `application/problem+json`.
- Separate normalized API problem and network errors.
- Safe handling of empty, invalid JSON, and non-ProblemDetails error responses.
- TanStack Query `QueryCache`/`MutationCache` global error orchestration.
- Shared presenter using Sonner for transient errors and contextual Alert where appropriate.
- Error details AlertDialog/Sheet with status, error code, trace ID, and copy action.
- React Error Boundary for render exceptions.
- React Hook Form mapping from ProblemDetails `errors` to field errors.
- Mechanism such as `suppressGlobalError` metadata to avoid duplicate global/local messages.

Use Polish UI text. Keep API codes stable and language-neutral. Do not leak technical server internals.

## API connectivity

- Read `VITE_API_BASE_URL` from environment/runtime configuration.
- Do not hardcode a production host or secret.
- Add a small health/status query to prove connectivity to the API.
- Document how the Vite dev server connects to the backend.

## Build gate

Run package install with the committed lockfile, typecheck, lint, relevant frontend tests, and Vite production build. Fix all errors. Run .NET regression build/tests too. Update `docs/BUILD_STATUS.md` and stop after Phase 5.
