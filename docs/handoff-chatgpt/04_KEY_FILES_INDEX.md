# Indeks kluczowych plików

## Shell & design

| Path | Rola |
|------|------|
| `src/ParcelFlow.Web/src/index.css` | Tokens, pf-floor, density, pf-enter |
| `src/ParcelFlow.Web/src/components/layout/AppShell.tsx` | Office nav + ImpersonationBanner |
| `src/ParcelFlow.Web/src/components/layout/WorkstationShell.tsx` | Tablet shell + Live badge |
| `src/ParcelFlow.Web/src/components/PageHeader.tsx` | Tytuły stron |
| `src/ParcelFlow.Web/src/components/ImpersonationBanner.tsx` | Amber stop impersonacji |
| `src/ParcelFlow.Web/src/components/CommandPalette.tsx` | Ctrl+K |
| `src/ParcelFlow.Web/src/router.tsx` | AppShell vs workstation routes |
| `src/ParcelFlow.Web/src/features/session/workspace-config.ts` | Workspaces + route permissions |
| `src/ParcelFlow.Web/src/features/session/SessionProvider.tsx` | Session + impersonate |
| `src/ParcelFlow.Web/src/lib/demo-persona.ts` | Headers + SignalR access token |
| `src/ParcelFlow.Web/src/features/realtime/operations-hub.tsx` | SignalR provider |

## Pages (review priority)

| Path | Notes |
|------|-------|
| `routes/dashboard-page.tsx` | StatisticsCard — AI KPI smell |
| `routes/work-page.tsx` | Workspace picker |
| `routes/supervisor-page.tsx` | Nadzór |
| `routes/packing-page.tsx` | office + `mode=workstation` |
| `routes/packing-workstation-page.tsx` | `/work/packing` wrapper |
| `routes/sorting-workstation-page.tsx` | `/work/sorting` |
| `routes/shipping-workstation-page.tsx` | `/work/shipping` |
| `routes/conveyors-page.tsx` | Sortownia office + KPI strip |
| `routes/settings-page.tsx` | Demo personas / impersonacja |
| `routes/orders-page.tsx` | Dobry wzorzec rejestru |

## API auth / realtime

| Path | Rola |
|------|------|
| `src/ParcelFlow.Api/Auth/DemoAuthenticationHandler.cs` | Persona + access_token |
| `src/ParcelFlow.Api/Auth/DemoPersonas.cs` | Seed personas |
| `src/ParcelFlow.Api/Program.cs` | CORS AllowCredentials, MapHub |
| `src/ParcelFlow.Application/Authorization/*` | Permissions, roles, Workspaces |
| `src/ParcelFlow.Api/Realtime/OperationsHub.cs` | Hub path |

## Docs

- `docs/BUILD_STATUS.md` — lab 0–11 + UI-P* + RBAC-P0–P5
