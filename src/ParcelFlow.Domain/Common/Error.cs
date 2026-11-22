namespace ParcelFlow.Domain.Common;

public record Error(
    ErrorCode ErrorCode,
    string Code,
    string Description,
    IReadOnlyDictionary<string, string[]>? ValidationErrors = null)
{
    public static Error Validation(
        IReadOnlyDictionary<string, string[]> validationErrors,
        string description = "One or more fields contain invalid values.") =>
        new(ErrorCode.Validation, "validation.failed", description, validationErrors);

    public static Error NotFound(string description, string code = "resource.not_found") =>
        new(ErrorCode.NotFound, code, description);

    public static Error Conflict(string description, string code = "resource.conflict") =>
        new(ErrorCode.Conflict, code, description);

    public static Error BusinessRule(string description, string code = "business_rule.failed") =>
        new(ErrorCode.BusinessRule, code, description);

    public static Error Unauthorized(string description = "Authentication is required.", string code = "auth.unauthorized") =>
        new(ErrorCode.Unauthorized, code, description);

    public static Error Forbidden(string description = "You are not allowed to perform this operation.", string code = "auth.forbidden") =>
        new(ErrorCode.Forbidden, code, description);
}
