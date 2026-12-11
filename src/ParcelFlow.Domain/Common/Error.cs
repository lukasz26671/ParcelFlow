namespace ParcelFlow.Domain.Common;

public record Error(
    ErrorCode ErrorCode,
    string Code,
    string Description,
    IReadOnlyDictionary<string, string[]>? ValidationErrors = null)
{
    public static Error Validation(
        IReadOnlyDictionary<string, string[]> validationErrors,
        string description = "Co najmniej jedno pole zawiera nieprawidłową wartość.") =>
        new(ErrorCode.Validation, ErrorCodes.ValidationFailed, description, validationErrors);

    public static Error NotFound(string description, string code = ErrorCodes.ResourceNotFound) =>
        new(ErrorCode.NotFound, code, description);

    public static Error Conflict(string description, string code = ErrorCodes.ResourceConflict) =>
        new(ErrorCode.Conflict, code, description);

    public static Error BusinessRule(string description, string code = ErrorCodes.BusinessRuleFailed) =>
        new(ErrorCode.BusinessRule, code, description);

    public static Error Unauthorized(
        string description = "Wymagane jest uwierzytelnienie.",
        string code = ErrorCodes.AuthUnauthorized) =>
        new(ErrorCode.Unauthorized, code, description);

    public static Error Forbidden(
        string description = "Nie masz uprawnień do wykonania tej operacji.",
        string code = ErrorCodes.AuthForbidden) =>
        new(ErrorCode.Forbidden, code, description);
}
