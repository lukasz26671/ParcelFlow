# ParcelFlow — Project Starting Document

> Canonical source of truth for developers and AI coding agents. Read this document before creating or changing the solution.

## 1. Product summary

**ParcelFlow** is a desktop-oriented fulfillment operations application for a small parcel processing center. It models the lifecycle of an order from intake through packing, conveyor movement, sorting, shipment handover, and exception resolution.

The initial application is a business-process simulation. It does not connect to real PLCs, industrial conveyor controllers, carrier networks, or warehouse hardware. Conveyor and sorting activity is represented by application data and controlled simulation/actions.

### Product goals

- Manage customers, products, orders, packages, packing stations, conveyor lines, sorting zones, carriers, shipments, and operational exceptions.
- Provide a warehouse control-tower dashboard for operational visibility.
- Model real workflows and state transitions rather than disconnected CRUD screens.
- Demonstrate relational data modeling, EF Core, LINQ, filtering, sorting, reporting, validation, and desktop UI design.
- Keep the code understandable enough to explain during laboratory reviews.
- Use .NET MAUI as the desktop host required by the course while using React for the full user interface.

## 2. Course requirements and constraints

The project must:

1. Use C# and .NET MAUI.
2. Use Entity Framework Core and LINQ.
3. Contain at least 8 relational tables, with at least 4 tables containing foreign keys.
4. Provide application menu/navigation.
5. Display and add records for every table without foreign keys.
6. Display and add records for tables with foreign keys, showing related business objects.
7. Use modal forms and selection controls when creating records with relationships.
8. Provide at least 4 genuine business/reporting views.
9. Provide filtering and sorting across application tables.
10. Provide at least 5 technically distinct additional features (UI rubric Lab V).
11. Be demonstrated incrementally during the five laboratory milestones. Do not defer the first working version until the end of the semester.

The laboratory project must use its own data model and database schema, different from the lecture project.

**Course compliance:** MAUI remains a real Windows desktop application project and hosts the React UI using `HybridWebView`. ASP.NET Core is a separate backend process. Confirm with the instructor that this interpretation satisfies the course's MAUI requirement during the first laboratory. Do not silently remove MAUI or replace it with a browser-only application.

## 3. Architecture decisions

### 3.1 Architectural style

Use a **modular monolith**.

- One ASP.NET Core Web API process/deployment.
- One Microsoft SQL Server database.
- Logical modules/features inside the application; they are not independently deployed services.
- No microservices, service mesh, message broker, or database-per-module.
- No gRPC or gRPC-Web.
- REST/JSON is the request/response API.
- SignalR is used for server-pushed operational updates when that feature is implemented.
- .NET Aspire is used for local orchestration and observability. Aspire does not imply microservices.

Do not add infrastructure only to make the architecture appear more complex.

### 3.2 Desktop host and frontend

- `.NET MAUI 11` is the Windows desktop host.
- MAUI uses `HybridWebView` to host the locally built React application.
- React + TypeScript + Vite provides the full application UI.
- shadcn/ui + Tailwind CSS provides the component and styling foundation.
- React calls the ASP.NET Core REST API directly using HTTP/JSON.
- Do not proxy ordinary React API calls through MAUI C# or Refit.
- Keep the HybridWebView JS/.NET bridge available only for actual native desktop capabilities if later needed, such as native file dialogs or desktop notifications.
- MAUI must not contain business rules, EF Core persistence, or a second copy of the backend domain model.
- During development, run the API through the Aspire AppHost and run React through Vite. MAUI can load its packaged React assets for desktop smoke testing.
- Do not embed the ASP.NET Core server process inside MAUI during the initial milestones. A managed local API sidecar may be considered only as a later packaging decision, not part of the initial architecture.

### 3.3 Backend and persistence

- ASP.NET Core Web API targeting `net11.0`.
- Entity Framework Core 11 with the official SQL Server provider (`Microsoft.EntityFrameworkCore.SqlServer`).
- Microsoft SQL Server is the only application database provider. Azure SQL is a compatible deployment option, not a second database architecture.
- Use LINQ for querying, filtering, sorting, pagination, aggregations, and reports.
- Prefer Minimal APIs grouped by feature/endpoint module for the initial implementation. Keep endpoint definitions thin and move use-case behavior into Application handlers.
- Use asynchronous I/O and propagate `CancellationToken`.
- Keep API request/response DTOs separate from EF Core entities and Domain objects.
- Use EF Core migrations as the schema source of truth. Do not use `EnsureCreated` as a replacement for migrations.
- Use explicit relationships, indexes, constraints, and delete behaviors.
- Use `AsNoTracking()` for read queries.
- Use transactions for multi-step operations that must be atomic.
- Do not create a generic repository for every `DbSet`. Prefer feature-specific handlers and narrowly scoped persistence abstractions.

### 3.4 Local SQL Server through Aspire

Default local workflow:

- Aspire AppHost declares one SQL Server resource and one `ParcelFlow` database.
- Use the official Aspire SQL Server hosting integration.
- Use `WithDataVolume()` for durable data and `WithPersistentLifetime()` for the container where supported. Keep any custom SQL password in Aspire user secrets, never in source control.
- Reference the database from the single API resource. Aspire supplies the connection configuration to the API.
- API reads the connection string using the name `ParcelFlow` and configures EF Core with `UseSqlServer`.
- Wait for database readiness before starting the API where the Aspire API allows it.

Alternative workflow:

- Developers may use an existing local SQL Server or Azure SQL instance.
- Supply `ConnectionStrings:ParcelFlow` using User Secrets, environment variables, or secure deployment configuration.
- Never commit SQL credentials or real connection strings.

The Aspire container workflow requires Docker Desktop or another supported container runtime. Document this prerequisite and the existing-SQL-Server alternative.

### 3.5 CQRS and dispatch

Implement a small, project-owned CQRS abstraction. **Do not use MediatR.**

Provide:

- `ICommand<TResponse>` and `IQuery<TResponse>` request contracts.
- `ICommandHandler<TCommand, TResponse>` and `IQueryHandler<TQuery, TResponse>` handler contracts.
- `ICommandDispatcher` and `IQueryDispatcher`.
- A small DI-based dispatcher that resolves the matching handler.
- Asynchronous FluentValidation execution before handler invocation.

Keep this implementation small and explicit. Do not create a reflection-heavy mediator clone or a general-purpose pipeline framework.

Commands change state. Queries do not change state. Queries use no-tracking reads and project to response DTOs. Commands enforce domain invariants and persist state changes transactionally where appropriate.

### 3.6 Native union Result pattern

Use the C# 15 native discriminated union syntax provided by the stable .NET 11 SDK. C# 15 is the default for `net11.0`; native union types do not require `LangVersion=preview`. Do not add OneOf or another third-party Result/Union package. Consult `docs/DEPENDENCY_BASELINE.md` and re-verify package updates before implementation.

The intended declaration is:

```csharp
public union Result<TValue, TError>(TValue, TError);
```

Application handlers use the concrete form `Result<TResponse, Error>`.

Use one typed error record, for example:

```csharp
public sealed record Error(
    string Code,
    string Description,
    ErrorKind Kind,
    IReadOnlyDictionary<string, string[]>? ValidationErrors = null);
```

`ErrorKind` should be a small enum such as `Validation`, `NotFound`, `Conflict`, and `BusinessRule`. Error codes are stable, language-neutral identifiers such as `package.not_found` or `package.state_conflict`.

Expected failures are returned as the `Error` union case, not thrown as exceptions. Success values are returned directly as the `TValue` union case. Consumers use pattern matching over both union cases. Do not introduce a second union (`AppError`, OneOf, etc.) unless a later, clearly documented requirement proves it necessary.

The compiler's exhaustive pattern matching should be used when mapping the union. Add unit tests for success and error cases.

### 3.7 Validation

Use FluentValidation on the backend.

- Reference the core `FluentValidation` package only.
- Execute validators asynchronously in the custom CQRS dispatcher/request validation component.
- Aggregate failures into `Error` with `Kind = Validation`, code `validation.failed`, and a field-to-message-array dictionary.
- Do not add `FluentValidation.AspNetCore` or rely on MVC automatic validation.
- Frontend Zod validation is for user experience only; server-side FluentValidation remains authoritative.

### 3.8 Unified error handling

All HTTP error responses must use **RFC 9457 Problem Details** with content type `application/problem+json`.

Use ASP.NET Core `AddProblemDetails`, a global `IExceptionHandler`, and `UseExceptionHandler` as the foundation. Add one centralized mapper that converts expected `Result<TValue, Error>` error cases into Problem Details. The global exception handler is a safety net for unexpected exceptions, not the primary path for normal business outcomes.

Required standard Problem Details fields:

- `type`
- `title`
- `status`
- `detail`
- `instance`, where applicable

ParcelFlow extension members:

- `code`: stable language-neutral error code.
- `traceId`: W3C `Activity.TraceId` when available, otherwise the request trace identifier.
- `errors`: optional dictionary of field names to arrays of validation messages.

Use this status mapping:

| Failure | HTTP |
|---|---:|
| Invalid HTTP/JSON payload | 400 |
| FluentValidation failure | 422 |
| Resource not found | 404 |
| Invalid current-state operation / duplicate resource | 409 |
| Business rule violation | 422 (use 409 if it is specifically a state conflict) |
| Unauthorized/forbidden, only if authentication is later added | 401 / 403 |
| Unexpected exception | 500 |

The status mapping must be centralized. Endpoints must not invent their own error payloads or mappings.

Global exception handling must:

- Log full exceptions with structured logging and trace correlation.
- Return safe generic 500 Problem Details.
- Never expose stack traces, SQL, connection strings, secrets, or unknown exception messages to users.
- Not turn expected `Result` failures into exception logs.
- Treat request cancellation deliberately and avoid converting normal cancellation into a spurious 500.

See `ERROR_HANDLING_CONTRACT.md` for the detailed UI contract and acceptance tests.

### 3.9 Frontend error UX

Implement one coherent global API error experience.

- Typed API client parses `application/problem+json` and distinguishes API failures from network failures.
- TanStack Query `QueryCache` and `MutationCache` route eligible errors to one shared presenter.
- shadcn/ui Sonner displays transient notifications.
- shadcn/ui Alert displays contextual errors that users can act on.
- An AlertDialog or Sheet displays safe diagnostics: status, stable error code, trace ID, and a copy-trace-ID action.
- `react-error-boundary` handles React render exceptions. It does not replace API error handling.
- React Hook Form maps `errors` from Problem Details onto fields.
- Do not show duplicate toast and inline errors for the same validation failure.
- User-facing UI copy is Polish. Machine error codes remain English/language-neutral.

### 3.10 Aspire, OpenTelemetry, and Azure Application Insights

- Add one Aspire AppHost and one ServiceDefaults project using stable releases compatible with .NET 11.
- AppHost models one API process and one SQL Server resource/database.
- ServiceDefaults configures standard health checks and OpenTelemetry.
- Capture ASP.NET Core request traces/metrics, outgoing HTTP instrumentation when applicable, runtime/process metrics, and structured logs.
- Use W3C trace context and include the trace ID in Problem Details and structured logs.
- Add useful custom `Activity` spans and metrics only for meaningful operations such as package creation, packing completion, and exception resolution.
- Keep metric labels low-cardinality and do not attach recipient/customer details or secrets.
- Local development exports telemetry to the Aspire dashboard over OTLP.
- Azure Monitor/Application Insights is optional and configuration-driven through `APPLICATIONINSIGHTS_CONNECTION_STRING`.
- Use the current supported Azure Monitor OpenTelemetry integration. Do not combine multiple OpenTelemetry distributions or create duplicate exporter pipelines.
- Do not add gRPC or microservices because Aspire is present.

### 3.11 SignalR

Use SignalR only for server-pushed operational updates, for example package status changes, conveyor state changes, and new exceptions.

- REST remains the source of truth for reading and issuing commands.
- SignalR events notify clients that data changed; clients can refetch the authoritative state through REST.
- Do not build an event broker, message bus, or distributed event architecture.

## 4. Initial relational model

This is a proposed starting model. Keep it coherent and implement it incrementally. It intentionally exceeds the course minimum while remaining within one SQL Server database.

### Tables without foreign keys

| Table | Purpose |
|---|---|
| `Customers` | Business or individual customers placing orders. |
| `Employees` | Warehouse employees/operators. |
| `ProductCategories` | Product classification. |
| `Carriers` | Delivery companies/carrier definitions. |
| `PackageTypes` | Carton, envelope, and pallet types with dimensions. |
| `ConveyorLines` | Conveyor line definitions and operational status. |

### Tables with foreign keys

| Table | Main relationships | Purpose |
|---|---|---|
| `Products` | `ProductCategoryId` → `ProductCategories` | Products handled by the fulfillment center. |
| `Orders` | `CustomerId` → `Customers` | Incoming customer orders. |
| `OrderItems` | `OrderId` → `Orders`; `ProductId` → `Products` | Order lines and quantities. |
| `PackingStations` | `AssignedEmployeeId` → `Employees` (nullable) | Packing workstations. |
| `Packages` | `OrderId` → `Orders`; `PackageTypeId` → `PackageTypes`; `PackingStationId` → `PackingStations`; `PackedByEmployeeId` → `Employees` | Physical packages created from orders. |
| `PackageItems` | `PackageId` → `Packages`; `OrderItemId` → `OrderItems` | Contents and quantities assigned to each package; supports split packing. |
| `SortingZones` | `ConveyorLineId` → `ConveyorLines` | Destinations/lanes on a conveyor line. |
| `Shipments` | `PackageId` → `Packages`; `CarrierId` → `Carriers`; `SortingZoneId` → `SortingZones` (nullable where appropriate) | Carrier handover and tracking. |
| `ShipmentEvents` | `ShipmentId` → `Shipments`; `EmployeeId` → `Employees` (nullable) | Append-only shipment lifecycle history. |
| `ExceptionCases` | `ShipmentId` or `PackageId` (at least one required); `AssignedEmployeeId` → `Employees` (nullable) | Operational exceptions, ownership, and resolution. |

This is 16 tables: 6 independent/reference tables and 10 tables containing foreign-key relationships. The course minimum is 8 tables and 4 FK-bearing tables. Implement the full model only after the foundation and migration workflow are proven.

### Domain rules

- A customer can have many orders.
- An order has one or more order items.
- A package belongs to an order and contains one or more `PackageItems`, each linked to an `OrderItem`; this supports splitting an order across several packages.
- A package uses one package type and is packed at one packing station by one employee.
- A shipment represents carrier handover for a package. Avoid duplicate active shipments for one package unless reshipment is deliberately modelled.
- Shipment events are append-only history records.
- A sorting zone belongs to one conveyor line.
- An exception references an affected package or shipment and has a lifecycle (`Open`, `InProgress`, `Resolved`, `Cancelled`).
- State transitions are enforced in backend application/domain logic, not only in React forms.
- Add unique indexes for order number, package number, tracking number, and other meaningful business identifiers.
- Use explicit decimal precision for quantities/amounts, lengths, weights, and timestamps appropriate to the domain.

## 5. Business workflows

Implement these one at a time:

1. **Order intake:** create an order for a customer and add products/order lines.
2. **Packing:** assign an order to a packing station, choose a package type, create a package, and record packed contents.
3. **Conveyor/sorting:** move a package through a conveyor line and assign a sorting zone. This is simulation, not PLC integration.
4. **Carrier handover:** assign a carrier/tracking reference, create shipment, and append a shipment event.
5. **Exception handling:** create, assign, update, and resolve an operational exception with history.

Every meaningful state change should have an explicit command handler, validation, persisted event/audit information where required, and traceable logs.

## 6. Business/reporting views

Implement at least four genuine reports using EF Core/LINQ projection and aggregation over persisted data:

1. **Fulfillment Performance:** orders received/completed, average order-to-package duration, throughput by day.
2. **Packing Station Analytics:** packages per station/operator, average packing duration, work distribution.
3. **Conveyor & Sorting Performance:** package counts per line/zone, sorted volume, sorting failures, congestion indicators based on persisted operational data.
4. **Exception & SLA Overview:** open/resolved exceptions, resolution time, categories/reasons, overdue operational items.

Do not hardcode dashboard metrics after demo data is seeded.

## 7. Additional features — choose at least five

The UI grading rubric asks for **five** technically distinct extras (Lab V). Candidates:

1. SignalR live operations updates.
2. PDF package labels or packing documents with QR/barcode representation.
3. CSV export for operational tables and reports.
4. Append-only audit/activity history for important state changes.
5. Lightweight conveyor/package-flow simulator with deterministic controls for demonstrations.
6. SQL Server backup/restore demonstration using SQL Server-native backup tooling, only if time and environment permit.

Implement at least five feasible, technically distinct features (the sixth is optional overflow). Prioritize finishing and demonstrating them over adding more infrastructure. See `docs/LAB_GRADING_MAP.md`.

## 8. Frontend design direction

Build a professional, desktop-first fulfillment control-tower UI.

- React + TypeScript + Vite.
- shadcn/ui + Tailwind CSS. Prefer one consistent primitive set from the installed shadcn style (currently radix-nova / Base UI where generated). Community shadcn registry components are allowed for Lab UI polish when they match that stack — do not mix incompatible Radix/Base UI implementations for the same control family.
- TanStack Router for navigation.
- TanStack Query for server state and caching.
- TanStack Table for data grids, with server-side filtering/sorting/pagination where appropriate.
- React Hook Form + Zod for forms (`z.guid()` for non-RFC demo GUIDs; Combobox for FK selection).
- Recharts for reporting charts.
- Lucide React for icons.
- Sonner for notifications.
- `react-error-boundary` for render errors.
- `@microsoft/signalr` for live operational updates in the relevant milestone.

Visual direction:

- Persistent sidebar and compact top bar.
- Dense but readable operational tables.
- Clear status indicators and workflow badges.
- Useful KPI cards and restrained charts.
- Dark theme may be the initial default; light theme is optional.
- Good keyboard navigation, contrast, focus indicators, empty/loading/error states.
- Avoid generic landing-page styling, excessive gradients, or unnecessary glassmorphism. It should feel like a real warehouse operations console.

Main feature areas: Dashboard, Orders, Products, Customers, Packing, Packages, Conveyor & Sorting, Shipments, Exceptions, Reports, and reference-data administration.

## 9. Target solution structure

Use a structure similar to this. Project names and generated template details may follow the current stable tooling, but the dependency boundaries must remain.

```text
ParcelFlow/
├── ParcelFlow.sln
├── global.json
├── Directory.Build.props
├── Directory.Packages.props
├── .editorconfig
├── .gitignore
├── README.md
├── docs/
│   ├── PROJECT_START_HERE.md
│   ├── ERROR_HANDLING_CONTRACT.md
│   ├── IMPLEMENTATION_ROADMAP.md
│   └── BUILD_STATUS.md
├── src/
│   ├── ParcelFlow.AppHost/          # Aspire AppHost, one API + one SQL Server resource
│   ├── ParcelFlow.ServiceDefaults/  # OpenTelemetry + health defaults
│   ├── ParcelFlow.Domain/           # Domain entities/rules; no infra dependency
│   ├── ParcelFlow.Application/      # CQRS, Result, Error, validators, handlers
│   ├── ParcelFlow.Infrastructure/   # EF Core SQL Server, migrations, seed data
│   ├── ParcelFlow.Api/              # ASP.NET Core Minimal API, ProblemDetails, SignalR
│   ├── ParcelFlow.Maui/             # .NET MAUI Windows host + HybridWebView
│   └── ParcelFlow.Web/              # React + TypeScript + Vite
└── tests/
    ├── ParcelFlow.UnitTests/
    └── ParcelFlow.IntegrationTests/
```

Suggested feature folders:

```text
Features/
├── Customers/
├── Products/
├── Orders/
├── Packing/
├── Packages/
├── Conveyor/
├── Sorting/
├── Shipments/
├── Exceptions/
└── Reports/
```

Within each feature, keep related commands, queries, handlers, validators, DTOs, and endpoints close together. Avoid dozens of projects and one enormous `Services` folder.

Dependency rules:

- Domain: no database, ASP.NET Core, MAUI, or UI dependencies.
- Application: references Domain and FluentValidation; owns CQRS contracts, `Result`, `Error`, validators, and handlers.
- Infrastructure: references Application and Domain; owns `ParcelFlowDbContext`, EF Core SQL Server mappings, migrations, and persistence implementations.
- API: references Application, Infrastructure, and ServiceDefaults; owns HTTP mapping, ProblemDetails, exception handling, OpenAPI, health endpoints, and SignalR.
- AppHost: orchestrates the single API and SQL Server resource; no business logic.
- ServiceDefaults: shared telemetry and health configuration.
- MAUI: desktop shell and HybridWebView only; no backend data access.
- Web: independent React/Vite project; no .NET domain or persistence references.
- UnitTests: unit coverage for Domain/Application behavior; references only directly tested projects.
- IntegrationTests: integration coverage through the API and its configured boundaries.

## 10. Configuration and secrets

Use environment-based configuration.

- `ConnectionStrings:ParcelFlow` for SQL Server.
- Aspire injects the database connection string in the local orchestrated workflow.
- For an existing local SQL Server, use .NET User Secrets or `ConnectionStrings__ParcelFlow` from the environment.
- `APPLICATIONINSIGHTS_CONNECTION_STRING` is optional and must never be committed.
- `VITE_API_BASE_URL` configures the frontend API endpoint for Vite development/build or a documented runtime configuration file.
- Keep `.env.example` limited to safe placeholders. Never commit actual credentials.
- Configure CORS for the Vite development origin and the verified HybridWebView origin. Do not guess the WebView origin and do not use `AllowAnyOrigin` in a credentialed/production policy.

## 11. Testing and quality expectations

- Unit tests for domain invariants.
- Unit tests for the native `Result<TValue, Error>` behavior and Result-to-HTTP mapping.
- Unit tests for CQRS dispatch and async validation.
- API integration tests for SQL Server-dependent flows, expected error responses, and unexpected exceptions.
- Frontend tests for Problem Details parsing, validation-field mapping, and global error presentation.
- Smoke test that the MAUI Windows host loads the bundled React app.
- Use SQL Server-compatible integration testing for relational behavior. Do not use EF Core InMemory to claim relational correctness.
- Ensure migrations can create an empty database from scratch.

## 12. Incremental implementation policy

The repository must remain buildable after each phase. Follow `IMPLEMENTATION_ROADMAP.md` and the prompts in `prompts/`.

**An AI coding agent must implement only the phase requested in the current prompt.** It must not continue to the next phase automatically.

For every phase:

1. Inspect the current repository and `docs/BUILD_STATUS.md`.
2. Confirm that the previous phase is marked `PASS`.
3. Make the smallest change set that satisfies the current phase.
4. Build/test the affected project immediately.
5. Run regression gates for projects that already exist.
6. Fix failures before adding more scope.
7. Update `docs/BUILD_STATUS.md` with exact commands and real results.
8. Stop and report what is ready and what remains.

Do not claim a build passed unless the command was actually run and returned success. If an SDK, workload, Docker runtime, or package compatibility issue blocks progress, report it precisely. Do not silently downgrade .NET 11 or replace SQL Server with SQLite/InMemory.

## 13. Laboratory mapping

Canonical UI-point breakdown: `docs/LAB_GRADING_MAP.md`. Phase prompts: 9 → Lab I–II UI, 10 → six forms, 11 → reports + five extras.

| Laboratory | Demonstrable result |
|---|---|
| I–II | Routing; layout ≥5 elements; homepage ≥8 UI elements; full nav menu; **two** basic business views (Orders + Customers/Products); schema/startup still green from earlier phases. |
| III–IV | **Six** rich business forms (Orders, Customers, Products, Packing, Shipments, Exceptions) with Combobox/modals for FKs; related object names; SQL persistence. |
| V | Filtering/sorting; **four** business reports; **five** technically distinct extras. |

Original course checklist (independent tables, FK lists, etc.) remains in force and is satisfied across Phases 7–11 — do not drop it when chasing UI points.

Prepare a small demo dataset and keep the latest completed laboratory milestone runnable.

## 14. Explicit exclusions

- No microservices.
- No gRPC or gRPC-Web.
- No MediatR.
- No OneOf or external Result/Union package.
- No `FluentValidation.AspNetCore` auto-validation package.
- No SQLite or EF Core InMemory as the application database.
- No database-per-module.
- No Kafka, RabbitMQ, Redis, Kubernetes, or distributed event broker.
- No real carrier integrations or PLC hardware integration in the initial scope.
- No business logic in React or MAUI.
- No EF Core access from React or MAUI.
- No hardcoded report metrics.

## 15. Official references

Re-check current stable documentation/package compatibility before choosing package versions. Do not assume older examples still apply.

- .NET support policy: https://dotnet.microsoft.com/en-us/platform/support/policy
- .NET MAUI support policy: https://dotnet.microsoft.com/en-us/platform/support/policy/maui
- C# union types: https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/union
- MAUI HybridWebView: https://learn.microsoft.com/dotnet/maui/user-interface/controls/hybridwebview
- EF Core releases: https://learn.microsoft.com/ef/core/what-is-new/
- EF Core SQL Server provider: https://learn.microsoft.com/ef/core/providers/sql-server/
- Aspire SQL Server integration: https://learn.microsoft.com/dotnet/aspire/database/sql-server-integrations
- ASP.NET Core error handling/ProblemDetails: https://learn.microsoft.com/aspnet/core/fundamentals/error-handling
- FluentValidation: https://docs.fluentvalidation.net/
- Aspire Service Defaults: https://learn.microsoft.com/dotnet/aspire/fundamentals/service-defaults
- Azure Monitor OpenTelemetry: https://learn.microsoft.com/azure/azure-monitor/app/opentelemetry-enable
- shadcn/ui: https://ui.shadcn.com/
- TanStack Query: https://tanstack.com/query/latest
- TanStack Table: https://tanstack.com/table/latest
- React Error Boundary: https://github.com/bvaughn/react-error-boundary

---

**Architecture summary:** .NET MAUI 11 Windows desktop host + HybridWebView + React/shadcn UI + one ASP.NET Core 11 modular-monolith API + EF Core 11 + one Microsoft SQL Server database + custom CQRS + native `Result<TValue, Error>` union + FluentValidation + RFC 9457 ProblemDetails + global exception handling + SignalR + .NET Aspire/OpenTelemetry + optional Azure Application Insights. No microservices and no gRPC.
