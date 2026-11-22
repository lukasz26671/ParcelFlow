# ParcelFlow — stan obecny (2026-11-21)

## Produkt

Lab WMS-light: zamówienia → paczki → wysyłki → incydenty → sortownia + raporty.  
Stack: **.NET 11 + Aspire + EF SQL Server API** + **React 19 / Vite / shadcn-ui** + MAUI HybridWebView.

## Web stack

- React 19, TanStack Router + Query + Table
- RHF + Zod, Sonner, SignalR (`/hubs/operations`)
- shadcn/ui w `components/ui/*`
- Fonts: IBM Plex Sans Variable + Barlow Condensed
- Tokens: `index.css` — blaze orange primary, admiral ink sidebar (świadomie nie purple / cream-serif)
- App version: **0.1.0**

## Auth (Development only)

- Scheme `ParcelFlowDemo`: header `X-ParcelFlow-Demo-Persona` (default **admin**)
- Impersonacja admina: `X-ParcelFlow-Impersonate` tylko gdy aktor ma `Users.Manage`; inaczej ignorowane
- SignalR: przeglądarka nie wysyła custom headerów na WebSocket → `accessTokenFactory` + query `access_token` (`persona` lub `persona|impersonate`); CORS `AllowCredentials`
- Catalogue `/api/session/demo-personas` wymaga `Users.Manage`
- Przełącznik person w Settings tylko dla admina; operatorzy widzą read-only sesję

## Trasy

### Biuro (AppShell)

| Route | Label | Permission (route guard) |
|-------|--------|---------------------------|
| `/` | Pulpit | Orders.Read |
| `/orders` … `/packages` | rejestry | jak w `workspace-config` |
| `/packing` | Pakowanie (office) | Packages.Pack |
| `/shipments` | Wysyłki | Shipments.Read |
| `/exceptions` | Incydenty | Incidents.Read |
| `/conveyors` | Sortownia | Sortation.Read |
| `/reports` | Raporty | Reports.Read |
| `/system` | System | System.Read |
| `/settings` | Ustawienia | open |
| `/work` | Wybór workspace | open |
| `/work/supervisor` | Nadzór | Reports.Read **and** Incidents.Resolve |
| `/access-denied` | Brak dostępu | — |

### Stanowiska (WorkstationShell, bez sidebara)

| Route | Rola |
|-------|------|
| `/work/packing` | tablet pakowania |
| `/work/sorting` | tablet sortowni (symulacja linii — jawnie) |
| `/work/shipping` | tablet wysyłek (tracking wewnętrzny) |

Picker `/work`: sekcje Hala / Biurko; przy **jednym** dostępnym obszarze — redirect.

## Persony demo (seed)

| Key | Imię | Rola |
|-----|------|------|
| packer | Anna Kowalska | Packer |
| sorter | Piotr Nowak | Sorter |
| shipping | Marta Wiśniewska | ShippingClerk |
| supervisor | Tomasz Zieliński | Supervisor |
| admin | Ewa Adamska | Administrator |
| viewer | Audytor | Viewer |

## Testy (ostatni green)

- `dotnet test`: **28 unit + 50 integration**
- Web: typecheck / vitest 9 / build OK

## Uruchomienie

```text
dotnet run --project src/ParcelFlow.AppHost
cd src/ParcelFlow.Web && npm run dev
# .env: VITE_API_BASE_URL=https://localhost:7183 (lub port Aspire)
```
