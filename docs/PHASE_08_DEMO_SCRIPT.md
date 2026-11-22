# Phase 8 — Laboratory demo script (Create Order slice)

## Prerequisites

1. SQL Express (or Aspire SQL) with ParcelFlow database migrated and seeded.
2. API running (`dotnet run --project src/ParcelFlow.Api` or AppHost).
3. Vite React: `npm run dev` in `src/ParcelFlow.Web` with `VITE_API_BASE_URL` pointing at the API.
4. Optional: MAUI Windows host after `npm run build:maui`.

Seeded references:

- Customer: `CUST-DEMO` / Demo Logistics Sp. z o.o.
- Product: `SKU-ROUTER-01` / Router Wi-Fi (249.99 PLN)
- Existing order number: `ORD-2026-0001` (use for conflict demo)

## Happy path

1. Open **Zamówienia** in the sidebar.
2. Confirm the seeded order appears in the list; select it and verify line items.
3. Fill **Nowe zamówienie**: choose the demo customer, keep a unique order number, add the router product with quantity `2`.
4. Submit. Expect HTTP 201, list refresh, and detail panel showing total `499,98 zł`.
5. In SQL Server, query:

```sql
SELECT TOP 5 o.OrderNumber, o.OrderedAtUtc, oi.Quantity, oi.UnitPrice
FROM Orders o
JOIN OrderItems oi ON oi.OrderId = o.Id
ORDER BY o.OrderedAtUtc DESC;
```

## Expected failures

1. **Validation (422):** clear the order number or set quantity to `0` and submit. Inline field errors appear; no duplicate toast.
2. **Conflict (409):** reuse `ORD-2026-0001`. Alert shows `order.number_conflict` and a `traceId`.
3. **Not found (404):** in DevTools, `GET /api/orders/{random-guid}` returns `order.not_found` with Problem Details.

## MAUI smoke (if Phase 6 green)

1. `npm run build:maui` then run the MAUI Windows project.
2. Navigate to Zamówienia and create one order against the same API.
3. Confirm CORS origin `https://0.0.0.1` still works and data persists.
