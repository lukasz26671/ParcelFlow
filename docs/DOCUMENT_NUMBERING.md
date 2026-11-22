# ParcelFlow document numbering

## Formats

| Object | Format | Series key | Period |
|---|---|---|---|
| Order | `ZAM-YYYY-######` | `ZAM` | calendar year (UTC) |
| Package | `PAC-YYYY-######` | `PAC` | calendar year (UTC) |
| Incident | `WYJ-YYYY-######` | `WYJ` | calendar year (UTC) |
| Internal shipment reference | `15YY########` | `TRK` | calendar year (UTC) |
| Customer code | `K#####` | `CUST` | `0` (non-yearly) |
| Product SKU | business-supplied | — | — |

GUIDs remain internal primary keys and must not be shown as the main document id.

## Allocation

- Table `DocumentNumberSeries` stores `(Series, PeriodYear, NextValue)`.
- Allocation uses SQL Server `MERGE … WITH (HOLDLOCK)` so concurrent creates cannot receive the same sequence.
- **Gaps are allowed.** Numbers that were allocated in a rolled-back transaction are not reused automatically.
- Seed / startup alignment raises `NextValue` above any existing business number so seed rows never collide with new allocations.

## Tracking distinction

`15YY########` is a **ParcelFlow-internal shipment reference**, not a carrier-issued tracking number.
Carrier tracking (when added later) must be a separate field.
