# Phase 3 Prompt — CQRS + Native Result Union + FluentValidation

Read `docs/PROJECT_START_HERE.md`, `docs/ERROR_HANDLING_CONTRACT.md`, `docs/IMPLEMENTATION_ROADMAP.md`, `docs/DEPENDENCY_BASELINE.md`, and `docs/BUILD_STATUS.md`. Precondition: Phase 2 is PASS. Implement **Phase 3 only**.

## Scope

Implement a small, understandable, project-owned CQRS layer in `ParcelFlow.Application`:

```csharp
public union Result<TValue, TError>(TValue, TError);
```

Handlers use `Result<TResponse, Error>`. Define one `Error` record with stable `Code`, safe `Description`, `ErrorKind`, and optional field-to-message-array validation errors.

Add:

- `ICommand<TResponse>` and `IQuery<TResponse>`.
- `ICommandHandler<TCommand, TResponse>` and `IQueryHandler<TQuery, TResponse>`.
- `ICommandDispatcher` and `IQueryDispatcher`.
- Small DI-based dispatchers.
- Async FluentValidation execution before handler invocation.
- Core `FluentValidation` package only.
- A way to aggregate `ValidationFailure` entries into `ErrorKind.Validation`, `validation.failed`, and a dictionary keyed by property name.
- Cancellation-token propagation.
- Tests for union success/error conversions, exhaustive matching, command/query dispatch, validation success/failure, and cancellation.

Verify that the installed stable C# 15 compiler supports the exact native union syntax in a small compile test before using it across the solution.

## Exclusions

- No OneOf or other third-party union/result package.
- No MediatR.
- No `FluentValidation.AspNetCore`.
- No reflection-heavy general-purpose mediator or complex pipeline framework.
- No ASP.NET Core `ProblemDetails` dependency in Application/Domain.
- No domain feature handlers yet, other than the smallest test/sample handler required to prove dispatch.

## Build gate

Build Domain/Application and the full solution. Run relevant unit tests and all previous test suites. Update `docs/BUILD_STATUS.md`, record C# language/compiler confirmation, and stop. Do not begin Phase 4.
