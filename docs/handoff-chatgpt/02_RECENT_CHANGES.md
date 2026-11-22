# Ostatnie zmiany (sesja przed tym handoffem)

## RBAC / Workspaces (P0–P5) — PASS

- Permission policies na API; `/api/session` + `availableWorkspaces`
- SessionProvider, route guards → `/access-denied`
- Demo seed: 5 operatorów + viewer
- `/work/packing|sorting|shipping` + WorkstationShell
- `/work/supervisor` — kolejki + otwarte incydenty (resolve z confirm)
- Impersonacja admina + amber banner
- Settings: persona switcher **tylko** Users.Manage

## SignalR „Offline”

Przyczyna: hub `RequireAuthorization` + brak custom headers na WebSocket + CORS bez credentials.  
Fix: `AllowCredentials`, `accessTokenFactory` → `access_token`, handler czyta query.

## Workspace picker UX

Po reakcji użytkownika na stos 5 identycznych Card: przebudowa na wiersze Hala/Biurko (bez Card farm). Nadal może wyglądać „SaaS chooser” (ikony kolorowe, headline) — kandydat do de-AI.

## Świadomie NIE zrobione w tej sesji

- Plan **de-aify UI/code** został przygotowany, potem anulowany na rzecz handoffu (ten ZIP).
- Brak produkcyjnego Identity / CRUD użytkowników
- Dashboard nadal używa `StatisticsCard` (shadcn-studio block)
- Martwy `useOperationsHub.ts` nadal w tree (duplikat)

## Wcześniejszy polish (nadal w kodzie)

Numery serwerowe, Incydenty/Sortownia PL, EntityLink, Settings/System, EntityDataTable na rejestrach, packing labels PDF.
