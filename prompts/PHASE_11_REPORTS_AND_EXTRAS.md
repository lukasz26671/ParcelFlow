# Phase 11 Prompt — Reports + five technical extras (Lab V)

Read `docs/PROJECT_START_HERE.md`, `docs/LAB_GRADING_MAP.md`, `docs/ERROR_HANDLING_CONTRACT.md`, `docs/IMPLEMENTATION_ROADMAP.md`, `docs/DEPENDENCY_BASELINE.md`, and `docs/BUILD_STATUS.md`. Precondition: Phase 10 is PASS (six forms demonstrable).

This phase covers remaining course/technical depth and the rubric’s **pięć dodatkowych elementów o zróżnicowanej implementacji technicznej** (12 pkt), plus filtering/sorting and the four business reports from `PROJECT_START_HERE.md`.

## A. Filtering & sorting (course Lab 5)

- Server-side filter/sort/pagination query params on main list endpoints.
- Allowlisted sort keys only; validated filters; LINQ projections.
- TanStack Table (or equivalent) wired to those params on at least the major modules.

## B. Four business reports

Implement from **persisted** SQL Server data via EF Core/LINQ aggregations (no hardcoded post-seed metrics):

1. Fulfillment Performance  
2. Packing Station Analytics  
3. Conveyor & Sorting Performance  
4. Exception & SLA Overview  

Date range filters, empty states, Recharts (or similar). Validate totals against known seed/test data.

## C. Five technically distinct extras (rubric: 5)

Implement **five** demonstrable, explainable extras. Recommended set:

1. **SignalR** operational updates (REST remains source of truth; hub notifies refresh).
2. **PDF** package label / packing slip with QR or barcode.
3. **CSV export** for at least one table and one report.
4. **Append-only audit / activity history** for important state changes.
5. **Conveyor / package-flow simulator** with deterministic demo controls.

Optional sixth if time: SQL Server backup/restore demo. Do **not** add brokers, Redis, Kubernetes, or microservices.

Community shadcn / registry UI is fine for report shells, export buttons, activity timelines, simulator panels — keep the stack coherent.

## Build gate

Sub-iterate: one report or one extra per verified chunk when needed. Full regression (.NET + web + MAUI smoke if touched). Update `docs/BUILD_STATUS.md` with Lab V checklist: filters, four reports, five extras, and a short oral-defense bullet list (“what is technically distinct”). Stop when the Lab V set is green.
