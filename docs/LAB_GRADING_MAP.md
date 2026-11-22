# ParcelFlow — Laboratory grading map (UI-focused rubric)

Source: course §2 *Zakres funkcjonalny projektu*. Map ParcelFlow phases to scoring so Lab demos stay incremental.

## Rubric → phase

| # | Requirement | Pts | Lab | ParcelFlow phase | Current notes |
|---|---|---|---|---|---|
| 1 | Routing między widokami | 3 | I–II | 5–6 foundation, **9 polish** | TanStack Router + AppShell links |
| 2 | Dwa podstawowe widoki biznesowe | 6 | I–II | **8** (Orders) + **9** (Customers or Products) | List + create, SQL-backed |
| 3 | Layout ≥ 5 elementów | 5 | II | **9** | Sidebar brand, nav, footer, top bar, content inset, toasts… |
| 4 | Strona główna ≥ 8 elementów UI | 6 | II | **9** | Dashboard control tower, not placeholders |
| 5 | Profesjonalne menu do wszystkich widoków | 4 | II | **9** | Full coverage of implemented routes |
| 6 | Sześć rozbudowanych formularzy biznesowych | 24 | III–IV | **10** | Orders, Customers, Products, Packing, Shipments, Exceptions |
| 7 | Pięć dodatkowych elementów technicznych | 12 | V | **11** | SignalR, PDF+QR, CSV, audit, simulator (recommended) |

**Total rubric points above:** 60. Backend/schema/EF/CQRS from Phases 2–8 support these demos and the original course checklist (8+ tables, FKs, reports, filtering).

## Overlap with original course milestones

| Original lab checklist | Covered by |
|---|---|
| Schema ≥8 tables / ≥4 FK | Phase 7 |
| Menu / navigation / startup | Phases 5–6, 9 |
| Independent table list/create | Phases 8–10 |
| FK displays + modal/combobox creates | Phases 8–10 |
| Four reports | Phase 11 |
| Filtering/sorting + ≥4 extras | Phase 11 (rubric asks for **5** extras) |

## UI stack policy

- React + TypeScript + Vite + TanStack Router/Query/Table + RHF + Zod + shadcn/ui.
- Community shadcn registries allowed when they improve Lab II–V demos.
- Do not mix incompatible primitive trees (Radix vs Base UI) for the same control family.
- Combobox for FK selection; `z.guid()` for non-RFC demo GUIDs.

## Demo order suggestion

1. **Lab I–II:** start MAUI/Vite → routing → layout → homepage → menu → Orders + second basic view.  
2. **Lab III–IV:** walk six forms with SQL proof and one ProblemDetails failure each.  
3. **Lab V:** filters, four reports, five extras.
