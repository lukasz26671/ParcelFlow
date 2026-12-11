# Audyt obrony przed wykładowcą (2026-11-21)

Krótka lista: co jest solidne, gdzie wykładowca „wgryzie się”, co już domknięto.

## Werdykt

Projekt jest **obronialny** na laboratoriach (MAUI HybridWebView, Aspire+SQL, EF/LINQ, CQRS własne bez MediatR NuGet, Result, RBAC na API, 16 tabel, raporty, 5 extras). Poniżej ryzyka i odpowiedzi.

## Co mówić na obronie (30 s każde)

| Temat | Odpowiedź |
|---|---|
| MAUI | Windows host; React w `HybridWebView`; API osobnym procesem Aspire — nie „strona w Chrome zamiast MAUI”. |
| Auth | **Tylko Development** — demo persony + permission claims. Produkcja = JWT/OIDC z tym samym modelem `permission`. |
| MediatR | **Nie używamy pakietu MediatR** — własne `ICommandDispatcher` / `IQueryDispatcher` + FluentValidation. |
| Domain | Encje + reguły w `FulfillmentRules` / handlerach (transaction script) — celowo proste pod lab. |
| Workflow | **Pack → Sort → ReadyForHandover → Ship** — bez skrótu pack→ship. |

## Checklist przed demo

1. Aspire: SQL + API healthy.
2. MAUI: `dotnet run` na Windows; F5 na głębokiej ścieżce nie daje Edge 404 (`index.html` bounce).
3. Persona **sortownik**: landing `/work/sorting`; logo nie wrzuca na 403 pulpit.
4. Pack → sort → status `ReadyForHandover` → wysyłka OK; ponowne „Spakuj” na `Packed` order zablokowane.
5. Sorter: 403 na raporty / create package (API), UI bez toast-spamu Forbidden.
6. Admin: impersonacja sortownika → workspace sortowni, nie stare menu.

## Domknięte w tym audycie

- Sort ustawia `ReadyForHandover` (nie zostaje w `Sorting`).
- Ship wymaga `ReadyForHandover`.
- Logo → `defaultLandingPath(permissions)`.
- Globalne toasty wyciszają 401/403.
- Unit testy `FulfillmentRulesTests`.

## Świadome ograniczenia (nie ukrywać)

- Demo auth Development-only; domyślna persona admin przy braku nagłówka.
- Vite/MAUI poza Aspire AppHost (zamierzone).
- Klienci/produkty pod `Orders.Read` / `Orders.Create` (brak osobnych `Customers.*`).
- README historycznie „Starter Pack” — zaktualizowany nagłówek.

## Rubryka Lab (`docs/LAB_GRADING_MAP.md`)

Mapowanie I–V jest pokryte fazami 8–11 + RBAC; trzymaj demo według Lab I–II → III–IV → V.
