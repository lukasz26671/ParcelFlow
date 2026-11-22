# Phase 4 Prompt — ProblemDetails + Global Exceptions + Aspire Observability

Read `docs/PROJECT_START_HERE.md`, `docs/ERROR_HANDLING_CONTRACT.md`, `docs/IMPLEMENTATION_ROADMAP.md`, `docs/DEPENDENCY_BASELINE.md`, and `docs/BUILD_STATUS.md`. Precondition: Phase 3 is PASS. Implement **Phase 4 only**.

## Backend error contract

- Configure `AddProblemDetails`, `IExceptionHandler`, and `UseExceptionHandler`.
- Implement one generic Result-to-HTTP mapper for `Result<TValue, Error>`.
- Pattern-match the native union cases; do not use OneOf, reflection, `dynamic`, or object-casting workarounds.
- Map success to endpoint-selected responses (200/201/204 as appropriate).
- Map `ErrorKind.Validation` to 422, `NotFound` to 404, `Conflict` to 409, and `BusinessRule` to 422 (409 for actual state conflict).
- Produce RFC 9457 Problem Details with `code`, `traceId`, and optional `errors` extension.
- Global exception handler returns a safe generic 500 problem and logs full exception details server-side with structured fields and trace correlation.
- Do not expose stack traces, SQL, connection strings, secrets, or unknown exception messages.
- Handle cancellation deliberately and do not turn normal request cancellation into a generic 500.
- Keep all mapping outside the Domain/Application layers.

## Observability

- Finish ServiceDefaults OpenTelemetry for ASP.NET Core request instrumentation, HTTP client instrumentation where used, runtime/process metrics, logs, and health checks.
- Verify Aspire dashboard logs/traces/metrics locally.
- Include the W3C trace ID in ProblemDetails and structured logs.
- Add optional Azure Monitor OpenTelemetry export controlled by `APPLICATIONINSIGHTS_CONNECTION_STRING`.
- Verify the current stable Azure Monitor package and ensure it is compatible with the Aspire/OpenTelemetry setup.
- Do not initialize two OpenTelemetry distributions or duplicate exporter pipelines.
- Do not add gRPC or microservices.

## Tests/build gate

Integration tests must prove 404, 409, 422, and safe 500 ProblemDetails behavior. Test `traceId` and validation `errors`. Run solution tests and verify telemetry in Aspire Dashboard. If Azure credentials are unavailable, test that the optional path is disabled by default and document the configuration required; do not claim Azure delivery was tested.

Update `docs/BUILD_STATUS.md` and stop after Phase 4.
