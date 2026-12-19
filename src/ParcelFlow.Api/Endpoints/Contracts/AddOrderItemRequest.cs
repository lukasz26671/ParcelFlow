using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Api.Endpoints.Contracts;

public sealed record AddOrderItemRequest(ProductId ProductId, int Quantity);