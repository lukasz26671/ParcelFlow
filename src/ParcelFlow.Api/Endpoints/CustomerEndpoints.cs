using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Customers;

namespace ParcelFlow.Api.Endpoints;

public sealed class CustomerEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/customers").WithTags("Customers");

        group.MapGet("/", async (
            string? search,
            bool? isActive,
            string? sortBy,
            string? sortDir,
            int? page,
            int? pageSize,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(
                    new GetCustomersQuery(search, isActive, sortBy, sortDir, page ?? 1, pageSize ?? 20),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersRead);

        group.MapPost("/", async (
            CreateCustomerRequest body,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Send(
                    new CreateCustomerCommand(
                        body.Code,
                        body.Name,
                        body.Email,
                        body.Phone,
                        body.AddressLine1,
                        body.City,
                        body.PostalCode,
                        body.Country,
                        body.IsActive),
                    cancellationToken),
                created => Results.Created($"/api/customers/{created.Id}", created)))
            .RequireAuthorization(Permissions.OrdersCreate);
    }
}

public sealed record CreateCustomerRequest(
    string? Code,
    string Name,
    string? Email,
    string? Phone,
    string? AddressLine1,
    string? City,
    string? PostalCode,
    string? Country,
    bool IsActive = true);
