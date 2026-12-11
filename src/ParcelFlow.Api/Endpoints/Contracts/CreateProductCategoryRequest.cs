namespace ParcelFlow.Api.Endpoints.Contracts;

public sealed record CreateProductCategoryRequest(
    string Code,
    string Name,
    string? Description = null);
