# ParcelFlow — Unified Error Handling Contract

This document defines the only supported error contract between the ASP.NET Core API and React UI.

## 1. Core rules

1. Expected application/business failures are returned as values in `Result<TValue, Error>`.
2. Unexpected failures remain exceptions and are handled globally.
3. Every HTTP error response uses RFC 9457 Problem Details with `application/problem+json`.
4. Every error has a stable machine-readable `code` and a `traceId` for support/telemetry correlation.
5. Error presentation is centralized in React, while actionable field errors remain next to their fields.
6. Never expose stack traces, SQL, secrets, connection strings, or unknown exception messages to end users.
7. Do not use exceptions as normal control flow for not-found, conflict, validation, or business-rule outcomes.

## 2. Application result type

Use the native C# union syntax supplied by the .NET 11/C# toolchain. No OneOf or external Result package.

```csharp
public union Result<TValue, TError>(TValue, TError);
```

Application handlers use `Result<TResponse, Error>`.

The application error is one typed value, not a second union hierarchy:

```csharp
public enum ErrorKind
{
    Validation,
    NotFound,
    Conflict,
    BusinessRule
}

public sealed record Error(
    string Code,
    string Description,
    ErrorKind Kind,
    IReadOnlyDictionary<string, string[]>? ValidationErrors = null);
```

Examples of stable codes:

- `validation.failed`
- `customer.not_found`
- `product.not_found`
- `package.not_found`
- `package.state_conflict`
- `conveyor.unavailable`
- `shipment.tracking_number_conflict`
- `system.unexpected_error`

Prefer small factory methods for common errors if they improve consistency. Do not add an `AppError` union or a second generic result abstraction.

Consumers pattern-match the two union cases. The API mapping layer should use exhaustive matching and one central mapping function. Domain/Application code must not reference ASP.NET Core `IResult` or `ProblemDetails`.

## 3. Error response format

Content type: `application/problem+json`.

Required RFC 9457 members:

- `type`
- `title`
- `status`
- `detail`
- `instance`, where applicable

ParcelFlow extensions:

- `code`: stable, language-neutral error code.
- `traceId`: W3C `Activity.TraceId` where available; otherwise a request trace identifier.
- `errors`: optional dictionary of field names to arrays of validation messages.

Example:

```json
{
  "type": "urn:parcelflow:problem:package-not-found",
  "title": "Package not found",
  "status": 404,
  "detail": "The requested package could not be found.",
  "instance": "/api/v1/packages/123",
  "code": "package.not_found",
  "traceId": "4bf92f3577b34da6a3ce929d0e0e4736"
}
```

Validation example:

```json
{
  "type": "urn:parcelflow:problem:validation-failed",
  "title": "Request validation failed",
  "status": 422,
  "detail": "One or more fields contain invalid values.",
  "instance": "/api/v1/packages",
  "code": "validation.failed",
  "traceId": "4bf92f3577b34da6a3ce929d0e0e4736",
  "errors": {
    "packageTypeId": ["The selected package type does not exist."],
    "weight": ["Weight must be greater than zero."]
  }
}
```

Rate limiting example:

```json
{
  "type": "urn:parcelflow:problem:rate-limit-exceeded",
  "title": "Too many requests",
  "status": 429,
  "detail": "Rate limit exceeded. Retry later.",
  "instance": "/api/v1/customers",
  "code": "http.429",
  "traceId": "4bf92f3577b34da6a3ce929d0e0e4736"
}
```

Business REST routes live under `/api/v1`. Health checks and SignalR hubs stay outside the versioned prefix.

Do not put internal exception messages, SQL, stack traces, server paths, credentials, or personally identifiable customer/recipient data into generic error responses.

## 4. Error kind to HTTP status mapping

One central mapper owns this mapping:

| `ErrorKind` | HTTP status | Typical code |
|---|---:|---|
| `Validation` | 422 | `validation.failed` |
| `NotFound` | 404 | `package.not_found` |
| `Conflict` | 409 | `package.state_conflict` |
| `BusinessRule` | 422 | `package.business_rule_violation` |

Transport-level malformed JSON/request errors use 400. Authentication/authorization may later use 401/403 if such a feature is added. Unexpected exceptions use 500.

Do not treat every failure as 400 or 500. Do not return HTTP 200 with an error-shaped body.

## 5. Backend responsibilities

### Application layer

- Define `Result<TValue, TError>` and `Error`.
- Define stable codes and safe descriptions.
- Execute FluentValidation validators asynchronously from the custom CQRS dispatch pipeline.
- Convert validation failures into one `Error` with `Kind = Validation`, code `validation.failed`, and field-keyed messages.
- Return not-found, conflict, and business-rule errors as Result error cases.
- Do not reference HTTP types or ProblemDetails in Domain/Application.

### API layer

- Configure `AddProblemDetails` and a global `IExceptionHandler`.
- Add one generic Result-to-HTTP mapper for `Result<TValue, Error>`.
- Map the success case to the correct success response for that endpoint (e.g. 200, 201, 204); do not force all successes to 200.
- Map the Error case to Problem Details using the centralized `ErrorKind` mapping.
- Include `traceId` on every generated problem response.
- Ensure validation failures include the `errors` extension.
- Ensure endpoint-level request binding/JSON errors use the same Problem Details conventions where ASP.NET Core allows customization.
- Global exception handler logs the full exception server-side with structured fields and correlation, then emits safe generic 500 content.
- Respect cancellation. Do not convert a client disconnect/cancellation into an ordinary unhandled 500.
- Do not log expected Result failures as unhandled exceptions.

The `Respond` helper shown below is the intended style, not a requirement to use exactly the same return signature:

```csharp
static IResult Respond<T>(
    Result<T, Error> result,
    Func<T, IResult> onSuccess)
{
    return result switch
    {
        T value => onSuccess(value),
        Error error => ProblemMapper.Map(error)
    };
}
```

For generic route handlers, verify the exact native union syntax and generated conversion/pattern-matching behavior with a compile test before adopting it across features. Avoid `dynamic`, reflection-based case inspection, or manual `object` casting.

## 6. Frontend normalized model

The React API client normalizes any failed response into either an API problem or a network/transport failure.

```ts
export type ApiProblemDetails = {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  instance?: string;
  code?: string;
  traceId?: string;
  errors?: Record<string, string[]>;
};

export class ApiProblemError extends Error {
  constructor(
    readonly problem: ApiProblemDetails,
    readonly status: number,
  ) {
    super(problem.detail ?? problem.title ?? "Operacja nie powiodła się.");
    this.name = "ApiProblemError";
  }
}

export class ApiNetworkError extends Error {
  constructor(message = "Nie można połączyć się z API.") {
    super(message);
    this.name = "ApiNetworkError";
  }
}
```

The parser must handle non-JSON bodies, empty responses, and non-Problem-Details errors safely. It must not assume every failed HTTP response contains a valid RFC 9457 body.

## 7. UI presentation policy

| Situation | UI behavior |
|---|---|
| Field validation | React Hook Form field errors; no duplicate generic toast. |
| Not found | Contextual not-found or empty state in the relevant page. |
| Conflict (409) | shadcn `Alert` with explanation and a refresh/retry action where meaningful. |
| Network/API unavailable | Sonner toast for transient failure or persistent page-level connection alert if the operation cannot continue. |
| Server error (5xx) | Global notification with safe message and trace reference; diagnostics available in AlertDialog/Sheet. |
| React render exception | `react-error-boundary` fallback with a recovery action. |

Use:

- shadcn/ui `Sonner` for transient notifications.
- shadcn/ui `Alert` for contextual problems.
- shadcn/ui `AlertDialog` or `Sheet` for safe diagnostics.
- `Button` for retry and copy-trace-ID actions.
- `react-error-boundary` for render failures.

Sonner and React Error Boundary are complementary. Neither replaces the API parser or Problem Details contract.

## 8. Global error orchestration

- Configure TanStack Query `QueryCache` and `MutationCache` with one shared error presenter.
- Allow query/mutation metadata such as `suppressGlobalError: true` when a feature intentionally handles an error inline.
- Avoid duplicate notification from both mutation callbacks and global cache handlers.
- Do not toast validation errors already shown beside fields.
- Keep user-facing UI copy in Polish; keep error codes language-neutral and stable.
- Use the trace ID as the support hand-off key to Aspire or Application Insights.

## 9. Diagnostic details

Safe diagnostics may show:

- Error code.
- HTTP status.
- Trace ID.
- Request path, if safe/useful.
- Timestamp, if available.

Provide a copy-trace-ID action. Never show stack traces, SQL text, raw unknown exception messages, tokens, secrets, connection strings, or recipient/customer personal data.

## 10. Observability correlation

- Use W3C trace context.
- Include `Activity.TraceId` in Problem Details.
- Ensure structured exception logs carry the same trace context.
- Use Aspire Dashboard locally and optional Azure Monitor/Application Insights in configured environments.
- Do not put trace IDs or other high-cardinality identifiers into metric dimensions. They belong in logs/traces and error details.

## 11. Acceptance tests

The error system is not complete until tests prove:

1. A successful `Result<T, Error>` maps to the endpoint's intended success status/body.
2. A `NotFound` error maps to 404 Problem Details with `code` and `traceId`.
3. A FluentValidation failure maps to 422 with the correct `errors` dictionary.
4. A conflict maps to 409 Problem Details.
5. A business-rule failure maps to 422 Problem Details.
6. An unexpected exception maps to safe 500 Problem Details and is logged server-side.
7. The React API client parses `application/problem+json`.
8. The React form adapter places API validation messages on the corresponding fields.
9. The global presenter does not duplicate inline validation errors.
10. React render errors are caught by the configured ErrorBoundary.
