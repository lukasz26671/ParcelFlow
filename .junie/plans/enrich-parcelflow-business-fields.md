---
sessionId: session-261225-184658-1wwx
---

# Recommendations

### Goal
Make product, customer, and order records more realistic for ParcelFlow’s parcel-fulfillment simulation, without introducing unrelated commerce or warehouse subsystems.

### Recommended first set
- **Product:** optional `Description`, optional `Barcode`, and optional positive `LengthCm`, `WidthCm`, and `HeightCm`. A barcode helps identify products during handling; dimensions complement the existing weight for packing decisions.
- **Customer:** optional Polish `NIP` and `ContactPerson`. Keep `Name` as the customer’s legal/person name and validate NIP checksum.
- **Order:** `Priority` (default `Normal`), optional `RequestedDeliveryDate`, and a recipient/delivery-address snapshot (`RecipientName`, `RecipientPhone`, `DeliveryAddressLine1`, `DeliveryCity`, `DeliveryPostalCode`, `DeliveryCountry`). Prefill the snapshot from the customer’s current profile at order creation, with order-specific overrides, so later customer edits do not rewrite an existing destination. Validate phone numbers with international-aware parsing.
- **Discounts:** support both per-line and order-wide discounts, each as a fixed amount or percentage, and preserve the applied discount data for order history.

### Scope boundaries
- Keep customer profiles to one primary address for now; snapshot the actual destination on each order.
- Keep one delivery address line; do not retain or expose `DeliveryAddressLine2`.
- Validate phone numbers server-side using international-aware parsing and normalize consistently; do not rely on a strict regex.
- Define discount scope, order of application, rounding, and caps so combined line and order-wide discounts cannot exceed the undiscounted value.
- Defer payment status/method, stock and reorder fields, multiple saved customer addresses, and carrier integrations; they need workflows beyond the current fulfillment model.
- Additive, nullable fields preserve existing records; new order defaults must preserve current creation behavior.

# Technical Design

### Current Implementation
- Domain entities use private constructors, static `Create` methods, explicit update methods, and `UpdateFrom`: `src/ParcelFlow.Domain/Entities/Catalog/Product.cs`, `src/ParcelFlow.Domain/Entities/Customers/Customer.cs`, and `src/ParcelFlow.Domain/Entities/Orders/Order.cs`.
- EF mappings are centralized in `src/ParcelFlow.Infrastructure/Persistence/Configurations/ProductConfiguration.cs`, `CustomerConfiguration.cs`, and `OrderConfiguration.cs`; migrations and the model snapshot live under `src/ParcelFlow.Infrastructure/Persistence/Migrations/`.
- Application changes follow feature command/handler/validator and DTO patterns. Examples include `CreateProductCommandHandler.cs`, `UpdateCustomerCommandHandler.cs`, `CreateOrderCommandHandler.cs`, `ProductDetailDto.cs`, `CustomerDetailDto.cs`, `OrderDetailDto.cs`, and `GetOrderByIdQueryHandler.cs`.
- The React forms maintain client-side schemas alongside those contracts: `src/ParcelFlow.Web/src/routes/products-page.tsx`, customer create/edit UI, and `src/ParcelFlow.Web/src/routes/orders-page.tsx`.
- `PRODUCT.md` defines ParcelFlow as a parcel-center fulfillment simulation, which favors product identification, package-fit data, and order delivery instructions over payment or inventory modeling.

### Key Decisions
- Keep product measurements as optional decimal centimeter fields, validated positive when supplied; not every catalog item will have known dimensions.
- Replace generic `TaxIdentifier` with optional normalized Polish `Nip`, validated using the Polish NIP checksum; do not impose uniqueness in this increment.
- Store delivery details as an order-time snapshot, with customer details as defaults and order-level overrides. This preserves order history when the customer profile changes.
- Apply line discounts before order-wide discounts; accept fixed amounts or percentages at either scope, round monetary values consistently with existing order prices, and cap discounts at the remaining applicable amount.
- Use the existing layered CRUD flow and additive EF migration; no new module or integration is required.

### Data Contracts
- Add product contract fields: `Description`, `Barcode`, `LengthCm`, `WidthCm`, `HeightCm`.
- Add customer contract fields: `Nip`, `ContactPerson`, and validated phone number data.
- Add order contract fields: `Priority`, `RequestedDeliveryDate`, `RecipientName`, validated `RecipientPhone`, and one-line delivery address fields. Use a date-only semantic for the requested date and default priority to `Normal`.
- Add per-order-item and order-wide discount contracts, each supporting a fixed amount or percentage and returning the applied discount/total values.
- Include these values in relevant create/update commands, validators, and detail DTOs; add barcode to product list/search contracts only if the existing list supports that use case.

### Architecture Diagram
```mermaid
graph LR
  Forms[React forms] --> Api[REST API contracts]
  Api --> Handlers[Application handlers]
  Handlers --> Domain[Domain entities]
  Domain --> Ef[EF configurations]
  Ef --> Db[SQL Server migration]
  Handlers --> Dtos[Read DTOs]
  Dtos --> Forms
```

### Risks
- Existing order rows need null-compatible delivery snapshot columns; new orders should populate a snapshot from the selected customer, while older rows remain readable.
- Product dimensions, Polish NIP checksums, and international phone numbers require consistent server/web validation and normalization.
- Changes to command records and DTOs must be propagated to API and TypeScript contracts to avoid breaking order/product/customer screens.
- Combined discounts need deterministic ordering, rounding, and upper bounds so discounted order totals never fall below zero.

# Testing

### Validation Approach
- Add domain/application tests for creation, update, defaults, and preservation of the order-time delivery snapshot.
- Verify EF model configuration and that the additive migration applies without losing existing customer, product, or order data.
- Build the .NET solution projects affected by the changes and run the unit/integration test suites available in the repository; run the web typecheck/build to validate contract and form updates.

### Key Scenarios
- Product dimensions reject zero/negative values when supplied; omitted dimensions and barcode remain valid.
- Customer profile create/update carries optional contact and tax identifier data through persistence and DTO reads.
- Invalid NIP checksums and malformed phone numbers fail validation; valid normalized values round-trip through persistence and DTO reads.
- A new order defaults its delivery snapshot from the customer, accepts an order-specific destination, and retains that snapshot after customer profile edits.
- Line and order-wide fixed/percentage discounts produce deterministic, capped totals and persist through order reads.
- Existing orders and products created before migration remain readable with the new optional fields unset.

# Delivery Steps

### ✓ Step 1: Add product identification and packing fields
Product records and catalog forms support descriptions, barcodes, and physical dimensions.

- Extend `Product` creation/update behavior and `ProductConfiguration` with optional description, barcode, and positive decimal centimeter dimensions.
- Propagate fields through product commands, validators, handlers, DTOs, and relevant list/detail mappings.
- Update `src/ParcelFlow.Web/src/routes/products-page.tsx` form schemas, create/edit payloads, and displayed product details as appropriate.
- Add domain/application validation tests for omitted and invalid dimensions and verify the product contract mapping.

### ✓ Step 2: Add customer business-contact metadata
Customer records and forms persist optional tax identification and contact-person details.

- Extend `Customer` creation/update methods and `CustomerConfiguration` for `TaxIdentifier` and `ContactPerson`, keeping both optional and normalizing input without country-specific format assumptions.
- Carry the fields through customer commands, validators, handlers, DTOs, and customer read mappings.
- Update the customer create/edit forms and TypeScript types, including `CreateCustomerDialog` and the customer route.
- Add tests proving create/update persistence and DTO round-tripping while preserving existing customer data.

### ✓ Step 3: Add order delivery planning and migrate the schema
Orders capture priority, a requested delivery date, and an order-time destination snapshot while existing records remain compatible.

- Extend `Order` and `OrderConfiguration` with `Priority`, `RequestedDeliveryDate`, recipient contact, and delivery address snapshot fields.
- Update order creation contracts, validation, handler, and `OrderDetailDto`/`GetOrderByIdQueryHandler`; default the destination from the selected customer and allow order-specific values to override it.
- Update `src/ParcelFlow.Web/src/routes/orders-page.tsx` to collect and display the new order planning data.
- Add the additive EF migration and model snapshot updates; verify legacy rows remain readable and test that later customer profile changes do not alter an existing order’s destination.

### ✓ Step 4: Refine customer/delivery validation and add discounts
Remove the unused second address line, use checksum-validated Polish NIP and international-aware phone validation, and support fixed or percentage discounts per order item and across the order.

- Remove `DeliveryAddressLine2` from order domain/API/DTO/UI/mapping contracts and update the database model/migration if the column was introduced.
- Replace `TaxIdentifier` with `Nip` throughout customer domain, API, validation, persistence, DTOs, and web forms; validate Polish NIP checksum while keeping it optional.
- Add international-aware server-side validation and consistent normalization for customer and order-recipient phone numbers, with corresponding form feedback and tests.
- Add fixed-amount or percentage discounts at both order-item and order-wide scope; define calculation order, rounding, caps, persistence, API contracts, DTOs, and order-entry/display UI.
- Add domain/application/integration tests for valid/invalid NIP and phone values, discount boundary cases, legacy records, and round-tripping; run affected .NET tests/build and web typecheck/build.