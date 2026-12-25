# ParcelFlow Build Status

## Environment preflight

| Item | Detected version/status | Notes |
|---|---|---|
| .NET SDK | `11.0.100` | Stable SDK selected in `global.json`; `latestPatch`, prerelease disabled. |
| .NET MAUI workload | `maui-tizen 11.0.0/11.0.100` | Windows MAUI target builds successfully on this machine. |
| Aspire tooling/templates | `Aspire.ProjectTemplates 17.0.0` | Updated from 13.4.6; AppHost targets `net11.0`. |
| EF Core SQL Server provider | `Microsoft.EntityFrameworkCore.SqlServer 11.0.0` | Added in Phase 2. |
| Node.js | `v24.18.0` | |
| Package manager | `npm 11.16.0` | `pnpm` has no active Node configuration; npm selected. |
| Docker/container runtime | Docker `29.5.3` | Used by Aspire SQL Server in Phase 2. |
| SQL Server alternative | Documented, not runtime-verified | Use `ConnectionStrings:ParcelFlow` via User Secrets/env. |

## Phase status

| Phase | Status | Date | Build/test summary | Notes |
|---|---|---|---|---|
| 0 — Environment preflight | PASS | 2026-11-20 | Stable SDK/tooling and package versions verified | Docker available; npm selected. |
| 1 — Buildable skeleton | PASS | 2026-11-20 | Solution restore/build, MAUI Windows build, web build, and smoke tests passed | |
| 2 — SQL Server + EF Core | PASS | 2026-11-20 | AppHost SQL + API healthy; `/health` includes SQL check | No domain tables. Custom `/health/live` and `/db/ping` removed in favor of MapDefaultEndpoints. |
| 3 — CQRS + Result + FluentValidation | PASS | 2026-11-20 | 7 unit tests + 1 integration smoke test passed | Result/Error live in Domain.Common. |
| 4 — ProblemDetails + observability | PASS | 2026-11-20 | 9 unit + 5 integration tests; Aspire traces/logs/metrics verified | Azure Monitor optional/disabled by default |
| 5 — React + unified error UX | PASS | 2026-11-20 | typecheck/lint/test/build + .NET regression | Polish shell + ProblemDetails client |
| 6 — MAUI HybridWebView | PASS | 2026-11-20 | MAUI Windows build + packaged React + CORS | Observed origin https://0.0.0.1 |
| 7 — Domain schema + migration | PASS | 2026-11-20 | 16 tables / 20 FKs on SQL Express + Aspire SQL; 9 unit + 10 integration | Idempotent demo seed |
| 8 — First vertical slice | PASS | 2026-11-20 | Create Order + OrderItems E2E; 14 unit + 16 integration; web + maui package | Vite/API/SQL Express verified |
| 9 — Lab I–II UI + 2nd basic view | PASS | 2026-11-20 | Customers + dashboard; 17 unit + 20 integration; web + maui package | Lab II UI rubric checklist below |
| 10 — Six rich business forms | PASS | 2026-11-20 | 21 unit + 28 integration; web typecheck/build | Lab III–IV six forms; see demo script below |
| 11 — Reports + 5 extras (Lab V) | PASS | 2026-11-20 | 21 unit + 34 integration; web + maui package | Lab V filters, 4 reports, 5 extras |
| UI-P0 — Audit baseline | PASS | 2026-11-20 | No code; screenshots in `docs/phase0-baseline/` | Professional UI prompt Phase 0 |
| UI-P1 — Design system + shell | PASS | 2026-11-20 | web typecheck/lint/test/build 0; MAUI auto-pack + unpackaged Debug | CommandDialog, density, empty rename |
| UI-P2 — DataTable registers | PASS | 2026-11-20 | Orders server-side table + pagination; EntityDataTable v8 | Packages/shipments/exceptions Card shells |
| UI-P3 — Numbering + document header | PASS | 2026-11-20 | 21 unit + 36 integration (concurrency); migration DocumentNumberSeries | Gaps allowed; internal tracking clarified |
| UI-P4 — Ops workflows + labels | PASS | 2026-11-20 | web typecheck/test/build 0; toast bottom-center | Packing workstation, label UX, conveyor SignalR state |
| UI-P5 — Activity + incidents + reports | PASS | 2026-11-20 | 21 unit + 36 integration; web typecheck/lint/test/build 0 | Audit entityId timeline; incidents resolve confirm; PL reports |
| UI-P6 — Final consistency | PASS | 2026-11-20 | 21 unit + 36 integration; web typecheck/lint/test/build/build:maui 0 | Related docs; EntityDataTable registers; toast theme sync |
| UI-P7 — Shell rail + register parity | PASS | 2026-11-20 | 21 unit + 36 integration; web typecheck/lint/test/build/build:maui 0 | Collapsed sidebar overflow fix; customers/products DataTable |
| RBAC-P0 — Workspaces audit | AUDIT | 2026-11-20 | 21 unit + 36 integration; web typecheck 0; no code | Awaiting approval of role matrix + Packing first |
| RBAC-P1 — Access contract | PASS | 2026-11-20 | 27 unit + 41 integration | Dev demo auth + permission policies + /api/session |
| RBAC-P2 — Nav + demo users | PASS | 2026-11-20 | 27 unit + 42 integration; web typecheck/test/build 0 | Session UI, guards, 5 seeded operators + viewer |
| RBAC-P3 — Packing + impersonation | PASS | 2026-11-20 | 27 unit + 44 integration; web typecheck/test/build 0 | `/work/packing` tablet shell; admin impersonate header |
| RBAC-P4 — Sorting + Shipping | PASS | 2026-11-20 | 27 unit + 47 integration; web typecheck/test/build 0 | `/work/sorting`, `/work/shipping` tablet shells |
| RBAC-P5 — Supervisor + admin guards | PASS | 2026-11-20 | 28 unit + 50 integration; web typecheck/test/build 0 | `/work/supervisor`; demo personas admin-only |
| UI-DeAI — Ops polish | PASS | 2026-11-21 | 28 unit + 50 integration; web typecheck/test/build/build:maui 0 | Drop KPI farm; denser work/supervisor/conveyors |

## Detailed phase log

### Phase 0 — Environment preflight

- Status: PASS
- Verified: .NET SDK `11.0.100`, .NET MAUI 11 template/workload, Aspire project templates `17.0.0`, Docker `29.5.3`, Node.js `v24.18.0`, and npm `11.16.0`.

### Phase 1 — Buildable skeleton

- Status: PASS
- Next allowed phase after Phase 1: `prompts/PHASE_02_SQL_SERVER_EF_CORE.md`.

### Phase 2 — SQL Server + EF Core

- Status: PASS
- Packages: `Aspire.Hosting.SqlServer 17.0.0`, `Microsoft.EntityFrameworkCore.SqlServer 11.0.0`, `Microsoft.EntityFrameworkCore.Design 11.0.0`, `Microsoft.Extensions.Diagnostics.HealthChecks 11.0.0`.
- Changes: AppHost SQL Server + `ParcelFlow` database with `WithDataVolume()` and `WithLifetime(ContainerLifetime.Persistent)`; `ParcelFlowDbContext`; DI registration on `ConnectionStrings:ParcelFlow`; CanConnectAsync health check registered into `AddHealthChecks` and exposed via ServiceDefaults `MapDefaultEndpoints` (`/health`, `/alive`).
- Commands executed:
  ```text
  dotnet restore ParcelFlow.sln
  Exit code: 0
  dotnet build ParcelFlow.sln --no-restore
  Exit code: 0
  dotnet test ParcelFlow.sln --no-build
  Exit code: 0
  dotnet run --project src/ParcelFlow.AppHost
  Exit code: 0
  aspire wait sql|ParcelFlow|api --status healthy
  Exit code: 0
  Invoke-WebRequest http://localhost:5133/health
  Exit code: 0 (200 Healthy)
  ```
- External SQL Server alternative: documented in README; not separately verified against a non-Aspire instance.
- Next allowed phase: `prompts/PHASE_03_CQRS_RESULT_VALIDATION.md`.

### Phase 3 — CQRS + native Result + FluentValidation

- Status: PASS
- C# 15 union confirmation: `public union Result<T>(T, Error);` in `ParcelFlow.Domain.Common` compiles on SDK `11.0.100` without preview language mode.
- Packages: `FluentValidation 12.2.0`.
- Changes: Domain owns `Result<T>`, `Error`, `ErrorCode`, and `ResultExtensions`; Application owns CQRS dispatchers, FluentValidation, smoke Ping command/query; no MediatR/OneOf/`FluentValidation.AspNetCore`.
- Commands executed:
  ```text
  dotnet build ParcelFlow.sln
  Exit code: 0
  dotnet test ParcelFlow.sln --no-restore
  Exit code: 0 (7 unit + 1 integration)
  ```
- Tests: Result success/error matching, command success, validation failure, query not-found, cancellation.
- Next allowed phase: `prompts/PHASE_04_PROBLEMDETAILS_OBSERVABILITY.md`.

### Phase 4 — ProblemDetails + observability

- Status: PASS
- Packages: `Azure.Monitor.OpenTelemetry.AspNetCore 1.6.0` (current stable on NuGet; optional exporter only), OpenTelemetry ASP.NET Core/HTTP/Runtime `1.18.0`.
- Changes:
  - API: `AddProblemDetails`, `IExceptionHandler` (`GlobalExceptionHandler`), `UseExceptionHandler`, central `ProblemDetailsMapper` for native `Result<T>` union matching.
  - Stable ProblemDetails extensions: `code`, `traceId`, optional validation `errors`; safe 500 without exception/stack leakage; cancellation not mapped to 500.
  - `Error` carries stable `Code` (`validation.failed`, `resource.not_found`, `resource.conflict`, `business_rule.failed`).
  - ServiceDefaults: ASP.NET Core + HTTP client instrumentation, runtime/process metrics via `AddRuntimeInstrumentation`, OTLP when Aspire sets endpoint; Azure Monitor only when `APPLICATIONINSIGHTS_CONNECTION_STRING` is set (mutually exclusive with OTLP).
  - Dev diagnostic routes for 409/422/500 mapping checks; README documents Azure Monitor configuration.
- Commands executed:
  ```text
  dotnet test ParcelFlow.sln --nologo --no-restore
  Exit code: 0 (9 unit + 5 integration)
  aspire start --non-interactive
  Exit code: 0
  aspire wait api --status healthy
  Exit code: 0
  curl.exe -k https://localhost:7183/api/smoke/missing
  Exit code: 0 (404 problem+json with resource.not_found + traceId)
  curl.exe -k https://localhost:7183/api/diagnostics/problems/exception
  Exit code: 0 (500 problem+json with system.unexpected_error; no internal message)
  aspire otel traces/spans/logs api --dashboard-url <dashboard-login>
  Exit code: 0 (404 + 500 traces; FAIL log correlated by TraceId)
  Aspire Dashboard Metrics UI: http.server.request.duration chart + System.Runtime meters present
  aspire stop --non-interactive
  Exit code: 0
  ```
- Tests: success 200, 404/409/422 ProblemDetails with `code`/`traceId`, validation `errors`, safe 500.
- Azure Monitor: not runtime-tested (no credentials); disabled by default; enable via `APPLICATIONINSIGHTS_CONNECTION_STRING`.
- Next allowed phase: `prompts/PHASE_05_REACT_ERROR_UI.md`.

### Phase 5 — React foundation + unified error UX

- Status: PASS
- Packages: React 19, Vite 8, Tailwind 4, shadcn (`radix-nova`), TanStack Router/Query/Table (Table pinned to v8), RHF, Zod, Recharts, Lucide, Sonner, `react-error-boundary`, Vitest.
- Changes: desktop shell with sidebar/topbar and placeholder routes; typed ProblemDetails API client; Query/Mutation global presenter; diagnostics page; RHF field-error mapping; health query via `VITE_API_BASE_URL`.
- Commands executed:
  ```text
  npm ci / npm install (lockfile updated)
  npm run typecheck
  Exit code: 0
  npm run lint
  Exit code: 0 (warnings only from generated shadcn/table)
  npm test
  Exit code: 0 (9 tests)
  npm run build
  Exit code: 0
  dotnet test ParcelFlow.sln --nologo
  Exit code: 0 (9 unit + 5 integration)
  ```
- Next allowed phase: `prompts/PHASE_06_MAUI_HYBRIDWEBVIEW.md`.

### Phase 6 — MAUI HybridWebView integration

- Status: PASS
- Observed HybridWebView `window.location.origin`: `https://0.0.0.1` (written by MAUI host to `%TEMP%\parcelflow-hwv-origin.txt` after load).
- CORS policy `ParcelFlowUi`: `http://localhost:5173`, `http://127.0.0.1:5173`, `https://0.0.0.1` (no `AllowAnyOrigin`).
- Changes: Vite `base: './'`; `npm run build:maui` copies `dist` → `ParcelFlow.Maui/Resources/Raw/wwwroot`; MainPage captures origin; API CORS wired; README packaging instructions.
- Commands executed:
  ```text
  npm run build:maui
  Exit code: 0
  dotnet build src/ParcelFlow.Maui/... -f net11.0-windows10.0.19041.0
  Exit code: 0
  aspire start --non-interactive
  Exit code: 0
  dotnet run --project src/ParcelFlow.Maui/... (packaged launch)
  Observed origin: https://0.0.0.1
  aspire resource api rebuild
  Exit code: 0
  OPTIONS /health Origin https://0.0.0.1 -> Access-Control-Allow-Origin: https://0.0.0.1
  OPTIONS /health Origin http://localhost:5173 -> Access-Control-Allow-Origin: http://localhost:5173
  GET /health + GET /api/diagnostics/problems/not-found with HWV Origin -> Healthy / 404 problem+json
  ```
- Vite browser mode remains available via `npm run dev` with the same CORS policy.
- Next allowed phase: `prompts/PHASE_07_DOMAIN_SCHEMA.md`.

### Phase 7 — Domain schema + SQL Server migration

- Status: PASS
- Model: 6 reference tables + 10 FK-bearing tables (Customers, Employees, ProductCategories, Carriers, PackageTypes, ConveyorLines, Products, Orders, OrderItems, PackingStations, Packages, PackageItems, SortingZones, Shipments, ShipmentEvents, ExceptionCases).
- Migration: `20261120184332_InitialDomainSchema` (EF Core SQL Server). Unique indexes for business ids; decimal precision; row versions; check constraints; filtered unique active shipment per package; ExceptionCases requires PackageId or ShipmentId.
- Seed: `DemoDataSeeder` with fixed GUIDs; skips when already present.
- Verified on:
  - Aspire SQL container (migrate/seed on API Development startup)
  - Local `.\SQLEXPRESS` via `dotnet ef database update` + Windows auth
- Metadata on SQL Express: 16 domain tables, 20 foreign keys.
- Commands executed:
  ```text
  dotnet ef migrations add InitialDomainSchema --project src/ParcelFlow.Infrastructure ...
  Exit code: 0
  aspire start / api healthy → Applying migration + Demo seed inserted
  Exit code: 0
  $env:ConnectionStrings__ParcelFlow = "Server=.\SQLEXPRESS;Database=ParcelFlow;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True"
  dotnet ef database update --project src/ParcelFlow.Infrastructure --startup-project src/ParcelFlow.Infrastructure
  Exit code: 0
  sqlcmd -S .\SQLEXPRESS → 16 tables, 20 FKs
  Exit code: 0
  $env:PARCELFLOW_SQL_DATABASE = "ParcelFlow_IntegrationTests"
  dotnet test ParcelFlow.sln --nologo
  Exit code: 0 (9 unit + 10 integration incl. SchemaTests)
  npm run build (ParcelFlow.Web)
  Exit code: 0
  ```
- Next allowed phase: `prompts/PHASE_08_FIRST_VERTICAL_SLICE.md`.

### Phase 8 — First end-to-end business vertical slice

- Status: PASS
- Slice: Create and view Orders with OrderItems for existing Customer + Product (seeded demo data).
- Backend: `CreateOrderCommand` (+ FluentValidation), `GetOrdersQuery`, `GetOrderByIdQuery`, customer/product lookups; `IParcelFlowDbContext`; EF transaction for order + items; Minimal API `/api/orders` + `/api/lookups/*`; Result → ProblemDetails (`customer.not_found`, `order.number_conflict`, validation).
- Frontend: `/orders` page — list, detail, create form (Zod + RHF), inline field errors, conflict Alert with `code` + `traceId`.
- Demo script: `docs/PHASE_08_DEMO_SCRIPT.md`.
- Commands executed:
  ```text
  dotnet build ParcelFlow.sln
  Exit code: 0
  dotnet test ParcelFlow.sln
  Exit code: 0 (14 unit + 16 integration; OrderSliceTests on .\SQLEXPRESS)
  npm run typecheck / lint / test / build / build:maui (ParcelFlow.Web)
  Exit code: 0
  Live API POST /api/orders → ORD-DEMO-* total 499.98; conflict on ORD-2026-0001 → 409 order.number_conflict
  sqlcmd → Orders rows persisted
  ```
- Next allowed phase: `prompts/PHASE_09_LAB_UI_AND_BASIC_VIEWS.md` (Lab I–II UI + second basic view; do not start until requested). See `docs/LAB_GRADING_MAP.md`.

### Phase 9 — Lab I–II UI + second basic business view

- Status: PASS
- Second basic view: **Customers** list + create (`/api/customers`, conflict on duplicate code).
- Dashboard: `/api/dashboard/summary` feeds live KPIs + recent orders/customers.
- Layout elements (≥5): (1) sidebar brand, (2) grouped nav menu, (3) sidebar footer + env badge, (4) top bar with breadcrumbs + mode, (5) main content inset, (6) Sonner toast region in `main.tsx`.
- Homepage UI elements (≥8): intro, quick actions, KPI orders/customers/products, API health, recent orders, recent customers, host origin.
- Nav: Operacje (Pulpit, Zamówienia, Klienci), Katalog i logistyka (wkrótce badges), Narzędzia (Raporty, Diagnostyka, Ustawienia).
- Routes: `/`, `/orders`, `/customers` ready; placeholders remain for upcoming modules; `/$` redirects home.
- Commands:
  ```text
  dotnet build ParcelFlow.sln
  Exit code: 0
  dotnet test ParcelFlow.sln
  Exit code: 0 (17 unit + 20 integration)
  npm run typecheck / lint / test / build / build:maui
  Exit code: 0
  ```
- UI polish pass (post Phase 9): Studio KPI cards; **demo UX** — search/filter chips, Tabs list↔create, Sonner success, „Wypełnij demo”, empty states, Products read-only catalog, cleaner nav (no dead wkrótce links).
- Next allowed phase: `prompts/PHASE_10_SIX_BUSINESS_FORMS.md` (do not start until requested).

### Phase 10 — Six rich business forms (Lab III–IV)

- Status: PASS
- Extended `IParcelFlowDbContext` with packing/shipment/exception DbSets; CQRS features + API groups for Products, Packages, Shipments, Exceptions.
- Six forms (demo):
  1. **Orders** (`/orders`) — customer Combobox, multi-line items, notes, order-number conflict (Phase 8).
  2. **Customers** (`/customers`) — address fields, active flag, code conflict (Phase 9).
  3. **Products** (`/products`) — category Combobox, price/weight, active flag, SKU conflict.
  4. **Packages** (`/packages`) — order + station + type + employee; package items from order lines; number conflict.
  5. **Shipments** (`/shipments`) — package + carrier Comboboxes; tracking; Created event on create; active-shipment conflict.
  6. **Exceptions** (`/exceptions`) — package and/or shipment; reason; assignment; resolve flow; case-number conflict.
- Seed samples: `K00001`, `RTR-AX1800`, `ZAM-2026-000001`, `PAC-2026-000001`, `152600000001`, `WYJ-2026-000001` (plus ELEC / DPD / KRT-M / ST-1 / P001).
- Create endpoints auto-assign document numbers when omitted (`ZAM-YYYY-######`, `PAC-…`, `WYJ-…`, tracking `15YY########`, customer `K#####`).
- Demo script: create product → create order → pack package → create shipment on new package → open exception → resolve; use Demo buttons for prefill; duplicate seeded numbers to show 409 banners.
- Commands:
  ```text
  dotnet build ParcelFlow.sln
  Exit code: 0
  dotnet test ParcelFlow.sln
  Exit code: 0 (21 unit + 28 integration)
  npm run typecheck / build (ParcelFlow.Web)
  Exit code: 0
  ```
- Next allowed phase: `prompts/PHASE_11_REPORTS_AND_EXTRAS.md` (do not start until requested).

### Phase 11 — Reports + five technical extras (Lab V)

- Status: PASS
- Deprecated prompts ignored: `PHASE_09_REMAINING_CRUD.md`, `PHASE_10_REPORTS_REALTIME_EXTRAS.md` (redirect to Phase 11 / Phase 10 forms).
- **A. Filtering/sorting:** server-side search/sort/page on Orders, Customers, Products, Packages, Shipments, Exceptions; allowlisted `sortBy`; invalid sort → 422.
- **B. Four reports** (`/api/reports/*` + `/reports` UI, Recharts, date range):
  1. Fulfillment Performance  
  2. Packing Station Analytics  
  3. Conveyor & Sorting Performance  
  4. Exception & SLA Overview  
- **C. Five extras (oral-defense distinctness):**
  1. **SignalR** `/hubs/operations` — notify refresh; REST remains source of truth  
  2. **PDF+QR** `GET /api/packages/{id}/label.pdf` (QuestPDF + QRCoder)  
  3. **CSV** orders export + fulfillment report export  
  4. **Audit** append-only `AuditEntries` + `/api/audit` timeline on conveyors page  
  5. **Conveyor simulator** status changes + sort package to zone (`/conveyors`)  
- Packages: `QuestPDF 2026.9.2`, `QRCoder 1.8.0`, `@microsoft/signalr`
- Commands:
  ```text
  dotnet test ParcelFlow.sln
  Exit code: 0 (21 unit + 34 integration)
  npm run typecheck / build / build:maui
  Exit code: 0
  ```
- Lab complete for current roadmap; further polish only if requested.

### UI Phase 1 — Design-system quality and app shell

- Status: PASS
- Changes: `CommandPalette` (Ctrl/Cmd+K), AppShell max-width + search trigger, `OperationalEmptyState`, density tokens, dashboard Cards (less `pf-panel`), PageHeader density, MAUI Debug unpackaged + auto `build:maui` with correct `wwwroot\` LogicalName (Rider MSIX stale-UI fix).
- Commands:
  ```text
  npm run typecheck / lint / test / build
  Exit code: 0 (9 frontend tests)
  ```

### UI Phase 2 — Document register DataTable

- Status: PASS
- Changes: `EntityDataTable` + `PaginationBar` (TanStack Table v8); Orders page uses server `search`/`status`/`sortBy`/`page`; row `DropdownMenu`; list pages use Card-like shells instead of raw `pf-panel`.
- Commands: same frontend gates as UI-P1 (exit 0).

### UI Phase 3 — Document identity and numbering

- Status: PASS
- Changes: `DocumentNumberSeries` + atomic SQL MERGE allocator in Infrastructure; seed alignment of counters; concurrent integration tests; `DocumentHeader` with copy-number; docs in `docs/DOCUMENT_NUMBERING.md`; shipment UI label “Nr przesyłki” (internal, not carrier).
- Gap policy: gaps allowed; committed numbers not reused.
- Commands:
  ```text
  dotnet test ParcelFlow.sln
  Exit code: 0 (21 unit + 36 integration)
  npm run typecheck / test / build
  Exit code: 0
  ```
### UI Phase 4 — Operational workflows and printed documents

- Status: PASS
- Changes:
  - Toasts: `position="bottom-center"`.
  - `/packing` workstation: queue (Received/Packing), scan input, qty verify, create package, label actions after success; pending/conflict/error feedback.
  - `PackageLabelActions`: preview dialog, download, print, reprint; clear non-carrier disclaimer + error Alert.
  - Sortownia: SignalR connection badge (live/reconnecting/offline), manual refresh, line unavailable hints, sort gated when no Running line.
  - `OperationsHubProvider` single hub connection for the app shell.
- Commands:
  ```text
  npm run typecheck / test / build
  Exit code: 0 (9 frontend tests)
  ```
- Next: UI Phase 5 (audit on documents, incidents polish, PL reports finishing) when authorized.

### UI Phase 5 — Activity, incidents, reports and finishing pass

- Status: PASS
- Changes:
  - Audit API: `entityId` filter on `GetAuditEntriesQuery` / `/api/audit`.
  - `DocumentActivityTimeline` on orders, packages, shipments, exception cases (real audit feed).
  - Incidents: server-side search/status, `DocumentHeader`, resolve `AlertDialog`, activity panel, filter empty states.
  - Reports: four PL operational reports with date range, empty/error states, CSV exports (fulfillment + orders).
  - Finishing: density tokens for register rows/detail stacks; ListToolbar chip `role=tab` + focus-visible; audit action PL labels.
- Commands:
  ```text
  dotnet test ParcelFlow.sln
  Exit code: 0 (21 unit + 36 integration)
  npm run typecheck / lint / test / build
  Exit code: 0 (9 frontend tests; lint warnings only, no errors)
  ```
- Screenshots: not re-captured in this run (no live UI session); visual check deferred to manual smoke.
- Next: UI Phase 6 (final consistency) when authorized.

### UI Phase 6 — Final consistency (post–Professional UI Phase 5)

- Status: PASS
- Note: `ParcelFlow_Professional_Product_and_UI_Prompt.md` ends at Phase 5; this phase closes remaining handoff gaps.
- Changes:
  - Order detail: related packages / nr przesyłki / open incidents (`OrderRelatedPackageDto` + `RelatedDocuments`).
  - Packages, shipments, exceptions registers: `EntityDataTable` + `PaginationBar` + Card shells + server-side search/status/sort (aligned with orders).
  - Toaster theme follows `document.documentElement` dark class (no broken `next-themes` without provider).
  - Removed unused `diagnostics-page.tsx` / `placeholder-page.tsx`.
  - MAUI wwwroot refreshed via `npm run build:maui`.
- Commands:
  ```text
  dotnet test ParcelFlow.sln
  Exit code: 0 (21 unit + 36 integration)
  npm run typecheck / lint / test / build / build:maui
  Exit code: 0 (9 frontend tests)
  ```
- Professional UI refinement series complete (UI-P0…UI-P6).

### UI Phase 7 — Collapsed shell rail + register parity

- Status: PASS
- Trigger: collapsed icon sidebar overlapped PF logo with `SidebarTrigger` (logo `size-9` + `px-3` wider than `--sidebar-width-icon`).
- Changes:
  - Icon-mode header: centered `size-8` mark, zero horizontal padding, footer hidden when collapsed.
  - Trigger stays in inset header with border/background (no `-ml-1` pull into rail); icon rail width `3.5rem`.
  - Nav icons centered in icon mode; active rail bar hidden when collapsed.
  - Customers + products: same `EntityDataTable` / Card / pagination pattern as other registers.
  - MAUI wwwroot refreshed.
- Commands:
  ```text
  dotnet test ParcelFlow.sln
  Exit code: 0 (21 unit + 36 integration)
  npm run typecheck / lint / test / build / build:maui
  Exit code: 0 (9 frontend tests)
  ```

### RBAC Phase 0 — Role-based workspaces audit

- Status: AUDIT (no code); awaiting approval of role/permission matrix and first workspace (Packing).
- Findings: no ASP.NET auth; open API; Employee/PackingStation exist as domain lookups; `/packing` is office-shell page; no 401/403 ErrorCode.
- Baseline: `dotnet test` 21+36 = 0; `npm run typecheck` = 0.

### RBAC Phase 1 — Access contract

- Status: PASS
- Changes:
  - `ErrorCode.Unauthorized` / `Forbidden` + ProblemDetails mapping (`auth.unauthorized` / `auth.forbidden`).
  - `Permissions`, `ParcelFlowRoles`, `RolePermissionMap`, `Workspaces.ResolveAvailable`, `ICurrentUser`.
  - Development-only `ParcelFlowDemo` auth: header `X-ParcelFlow-Demo-Persona` (`packer|sorter|shipping|supervisor|admin|viewer|anonymous`); default **Administrator** when header omitted.
  - Permission policies on business endpoints; `/api/session`; SignalR hub requires auth; smoke/diagnostics anonymous.
  - Tests: role→permission mapping, 401 anonymous, 403 packer/reports, packer orders OK, session admin default.
- Commands:
  ```text
  dotnet test ParcelFlow.sln
  Exit code: 0 (27 unit + 41 integration)
  ```
- Next: RBAC Phase 2 (workspace navigation + guards) when authorized — no frontend session client yet (Dev default admin keeps UI working).

### RBAC Phase 2 — Workspace navigation, guards, demo users

- Status: PASS
- Demo users (Employees + personas):
  - Anna Kowalska (P001) — Packer
  - Piotr Nowak (S001) — Sorter
  - Marta Wiśniewska (W001) — ShippingClerk
  - Tomasz Zieliński (K001) — Supervisor
  - Ewa Adamska (A001) — Administrator
  - Audytor — Viewer (bez Employee)
- Changes: `/api/session` (+ jobTitle/personaKey), `/api/session/demo-personas`; SessionProvider; route guards → `/access-denied`; `/work` picker; filtered AppShell/CommandPalette; Settings Development persona switcher (header only, not production auth); SignalR sends demo header.
- Commands:
  ```text
  dotnet test ParcelFlow.sln
  Exit code: 0 (27 unit + 42 integration)
  npm run typecheck / test / build
  Exit code: 0 (9 frontend tests)
  ```
- Next: RBAC Phase 3 — Packing Workspace tablet shell (`/work/packing`) when authorized.

### RBAC Phase 3 — Packing workspace + admin impersonation

- Status: PASS
- Impersonation (Development only):
  - Header `X-ParcelFlow-Impersonate` honored only when actor has `Users.Manage`; otherwise ignored (no escalation).
  - Session DTO: `isImpersonating`, `impersonatorDisplayName`, `impersonatorPersonaKey`.
  - UI: Settings impersonation list + amber banner with stop; localStorage key separate from persona switch.
- Packing workspace:
  - `/work/packing` uses `WorkstationShell` (no office sidebar); office `/packing` kept with „Tryb tablet” link.
  - Touch-oriented queue/scan/submit; auto-fill employee/station/type from session + lookups.
- Tests: admin→packer impersonation (permissions + 403 reports); packer impersonate-header ignored.
- Commands:
  ```text
  dotnet test ParcelFlow.sln
  Exit code: 0 (27 unit + 44 integration)
  npm run typecheck / test / build
  Exit code: 0 (9 frontend tests)
  ```
- Next: RBAC Phase 4 (Sorting / Shipping workspaces) when authorized — stop here.

### RBAC Phase 4 — Sorting and Shipping workspaces

- Status: PASS
- `/work/sorting` — touch-first WorkstationShell: scan package, zone buttons, conveyor simulator (explicitly labeled), session recent assigns; Assign gated by `Sortation.Assign`.
- `/work/shipping` — queue of packages without active shipment, scan, create internal tracking shipment; Create gated by `Shipments.Create`.
- Workspace picker paths updated; office `/conveyors` and `/shipments` keep „Tryb tablet” links.
- Tests: packer 403 conveyors; sorter OK + sorting workspace; shipping clerk OK shipments + 403 sort assign.
- Commands:
  ```text
  dotnet test ParcelFlow.sln
  Exit code: 0 (27 unit + 47 integration)
  npm run typecheck / test / build
  Exit code: 0 (9 frontend tests)
  ```
- Next: RBAC Phase 5 (Supervisor / admin workspaces) when authorized — stop here.

### RBAC Phase 5 — Supervisor board + admin leakage guards

- Status: PASS
- `/work/supervisor` — shift board: open incidents (resolve with confirm), packing queue, ship-ready packages, recent shipments, conveyor fault alert; links to reports/workspaces. Requires `Reports.Read` + `Incidents.Resolve` (matches backend `Workspaces.Supervisor`).
- Admin/office: existing AppShell remains the administration surface. **No production user/role CRUD** (demo auth only; not in scope).
- Leakage guards: demo persona catalogue + Settings switcher require `Users.Manage`; packer gets 403 on `/api/session/demo-personas`; operators see read-only session card instead of role switcher.
- Tests: supervisor workspace + reports OK; viewer no supervisor / resolve 403; packer forbidden demo-personas; unit supervisor vs viewer workspaces.
- Commands:
  ```text
  dotnet test ParcelFlow.sln
  Exit code: 0 (28 unit + 50 integration)
  npm run typecheck / test / build
  Exit code: 0 (9 frontend tests)
  ```
- Role-based workspaces prompt complete (Phases 0–5). Stop here.

### UI-DeAI — Operations polish (2026-11-21)

- Status: PASS
- Dashboard: removed StatisticsCard / faux trends / pf-enter; compact Pulpit + orders-first hierarchy.
- `/work`: neutral list (Hala/Biurko); `canAccessWorkspace` also checks route path; stable sole-workspace redirect.
- Supervisor: denser sections; explicit loading/error/empty per query.
- Conveyors: table + status DropdownMenu; inline counts; no KPI cards.
- AppShell/PageHeader/WorkstationShell: less chrome; nav visibility via `canAccess`.
- Workstation grids: 3-col from `xl`; exact scan match only.
- Dead code removed: `useOperationsHub.ts`, `statistics-card-01`, `DemoEmpty`, `StatCardsSkeleton`, stub hook, `previewLabelInTab`.
- Commands: web typecheck/test/build/build:maui 0; `dotnet test` 28+50; `dotnet build` solution + MAUI Windows 0.
