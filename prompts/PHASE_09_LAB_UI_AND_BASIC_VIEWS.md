# Phase 9 Prompt — Lab I–II UI polish + second basic business view

Read `docs/PROJECT_START_HERE.md`, `docs/LAB_GRADING_MAP.md`, `docs/ERROR_HANDLING_CONTRACT.md`, `docs/IMPLEMENTATION_ROADMAP.md`, `docs/DEPENDENCY_BASELINE.md`, and `docs/BUILD_STATUS.md`. Precondition: Phase 8 is PASS.

This phase scores the **UI / navigation / homepage** laboratory items and completes the **second basic business view**. Do **not** implement the remaining rich form views, reports, or Lab V extras here.

## Rubric targets for this phase

| Rubric item | Points | Lab | Done when |
|---|---|---|---|
| Routing | 3 | I–II | Every real view is reachable via TanStack Router; deep links and catch-all redirect work; sidebar active state matches route. |
| Two basic business views | 6 | I–II | **Orders** (already from Phase 8) + **one more** basic view (Customers **or** Products): list + create, persisted to SQL Server. |
| Professional layout (≥5 elements) | 5 | II | App shell has ≥5 distinct layout pieces (e.g. sidebar brand, nav menu, sidebar footer, top bar/title, breadcrumbs or contextual actions, main content inset, status/toast region). |
| Professional homepage (≥8 UI elements) | 6 | II | Dashboard is a real control-tower home with ≥8 concrete UI elements (KPI cards, status badges, shortcuts, recent lists, charts/sparklines, health, empty/loading states — not placeholders). |
| Professional navigation menu | 4 | II | Menu covers **all** current routes; readable Polish labels; icons; collapse/expand; keyboard-friendly; no dead “coming soon” links for implemented modules. |

## UI / shadcn rules

- Prefer **shadcn/ui** primitives already in the project (radix-nova / Base UI where installed).
- Community shadcn registry components are allowed when they improve the lab demo (e.g. richer sidebar, breadcrumbs, KPI cards, command palette, data-table patterns). Install via `npx shadcn@latest add …` / registry URL.
- Do **not** mix incompatible Radix vs Base UI trees for the same control type. Match the installed stack.
- Keep Polish copy for operator-facing UI.
- FK fields use **Combobox** (searchable), not raw `<select>`, whenever choosing related entities.
- Forms: React Hook Form + Zod client UX; FluentValidation remains authoritative; ProblemDetails field mapping stays intact.
- Use `z.guid()` (not strict `z.uuid()`) for demo seed IDs that are GUID-shaped but not RFC UUID variants.

## Required deliverables

1. **Layout audit + upgrade** — count and document ≥5 layout elements in BUILD_STATUS; polish AppShell for Lab II.
2. **Dashboard homepage** — replace Phase 5/8 placeholders with ≥8 real UI elements fed by API where possible (orders count, open exceptions stub OK only if labeled; prefer live Order/Customer/Product lookups already available).
3. **Nav menu** — include Orders and the second basic module; keep Diagnostics/Reports/Settings; remove or clearly disable unimplemented destinations.
4. **Second basic business view** — recommended: **Customers** list + create (simpler than packing). Products is acceptable if Customers already exists. Must hit API + SQL Server.
5. Routing smoke: Vite + (if Phase 6 green) MAUI-hosted React.

## Out of scope

- The six rich Lab III–IV form views beyond the second basic one.
- Full CRUD for every table.
- Reports, SignalR, PDF, CSV, simulator, audit extras.

## Build gate

Prove routing, layout, homepage element count, menu coverage, and the second basic view against SQL Server. Run .NET + web regression gates. Update `docs/BUILD_STATUS.md` with a short Lab II demo checklist (layout element list, homepage element list, routes). Stop. Next: `prompts/PHASE_10_SIX_BUSINESS_FORMS.md`.
