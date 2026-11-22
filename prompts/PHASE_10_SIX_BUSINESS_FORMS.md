# Phase 10 Prompt — Six rich business form views (Lab III–IV)

Read `docs/PROJECT_START_HERE.md`, `docs/LAB_GRADING_MAP.md`, `docs/ERROR_HANDLING_CONTRACT.md`, `docs/IMPLEMENTATION_ROADMAP.md`, `docs/DEPENDENCY_BASELINE.md`, and `docs/BUILD_STATUS.md`. Precondition: Phase 9 is PASS.

Implement **six rozbudowane widoki biznesowe w formie formularzy** (24 pkt). Work in small buildable groups; one agent run may complete 1–2 forms if that keeps the gate green. Do not dump all six unverified.

## Target six forms (map to ParcelFlow workflows)

| # | View | Why it counts as “rozbudowany” |
|---|---|---|
| 1 | **Orders** (expand Phase 8) | Customer Combobox, multi-line items, notes, conflict on order number, detail pane. |
| 2 | **Customers** | Create/edit with address fields, active flag, unique code validation. |
| 3 | **Products** | Category Combobox (modal or nested create OK), price/weight, active flag. |
| 4 | **Packing / Packages** | Order + packing station + package type selectors; create package + package items from order lines. |
| 5 | **Shipments** | Package + carrier Comboboxes; tracking number; status; shipment event on create. |
| 6 | **Exceptions** | Link to package and/or shipment; reason, priority/status, assignment notes; resolve flow. |

If schema/time forces a swap, replace at most one with **Conveyor / Sorting assignment** form — document why in BUILD_STATUS. Still deliver **six** form views.

## Form quality bar (every form)

- Multi-section layout (identity, relations, details) — not a single bare field.
- Client Zod + server FluentValidation; inline ProblemDetails errors; at least one non-validation error presentation (409/404) where domain allows.
- Related entities via **Combobox** (and modals for “create related” when useful). Community shadcn extras (date picker, number field, fieldset, stepper, sheet/drawer) are encouraged.
- List + create on the same module page or clearly linked routes; show related object **names**, never only GUIDs.
- Persist through CQRS → EF Core SQL Server; transactions when writing parent+children.
- Filtering/sorting may be light here; full table filter story can finish in Phase 11 if needed for Lab V — but each list must be usable for demo.

## Backend expectations

- Feature folders under Application + API endpoint groups.
- LINQ/`AsNoTracking` for reads; projections to DTOs.
- Respect unique indexes and check constraints from Phase 7.
- Extend seed only if a form needs a second product/category/carrier for a clean demo.

## Out of scope

- Polishing homepage/layout beyond what Phase 9 already shipped (unless a form needs a nav entry).
- The four reports and five Lab V technical extras (Phase 11).

## Build gate

After each form (or pair): API integration test for happy path + one expected error; web typecheck/lint/build; SQL persistence check. When all six are done, update `docs/BUILD_STATUS.md` with a Lab III–IV demo script listing the six forms and sample data. Stop. Next: `prompts/PHASE_11_REPORTS_AND_EXTRAS.md`.
