# Phase 7 Prompt — ParcelFlow Domain Schema and SQL Server Migration

Read `docs/PROJECT_START_HERE.md`, `docs/ERROR_HANDLING_CONTRACT.md`, `docs/IMPLEMENTATION_ROADMAP.md`, `docs/DEPENDENCY_BASELINE.md`, and `docs/BUILD_STATUS.md`. Precondition: Phase 6 is PASS. Implement **Phase 7 only**.

## Scope

Implement the initial relational model defined in `docs/PROJECT_START_HERE.md`:

- 6 independent/reference tables: Customers, Employees, ProductCategories, Carriers, PackageTypes, ConveyorLines.
- 10 FK-bearing tables: Products, Orders, OrderItems, PackingStations, Packages, PackageItems, SortingZones, Shipments, ShipmentEvents, ExceptionCases.

For every entity configure:

- Primary keys and required/optional fields.
- Explicit foreign keys and navigation relationships.
- Sensible delete behaviors and referential constraints.
- Unique indexes for business identifiers.
- Explicit SQL Server column types and decimal precision for weights, dimensions, quantities, and monetary values.
- Concurrency/state fields where the process requires them.

Create the first EF Core migration with SQL Server provider and apply it to a clean database. Add a small deterministic demo seed strategy that does not duplicate records on repeated runs.

Do not add extra entities/tables unless justified in the docs. Do not use `EnsureCreated`, SQLite, or EF InMemory. Verify the table and FK count against SQL Server metadata or migration output.

## Tests/build gate

- Apply migration against an empty SQL Server database.
- Verify at least 8 tables and at least 4 FK-bearing tables (target all 16 tables and 10 FK-bearing tables above).
- Verify relationships, unique constraints, and delete behavior using SQL Server integration tests.
- Verify seed behavior is repeatable.
- Run full .NET build/tests and frontend regression build.

Update `docs/BUILD_STATUS.md` and stop after Phase 7.
