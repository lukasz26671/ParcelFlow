using ParcelFlow.Api.Configuration;
using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Customers;
using ParcelFlow.Domain.Ids;
using ParcelFlow.Application.Common.Paging;
using ParcelFlow.Api.Endpoints.Helpers;
using ParcelFlow.Api.Endpoints.Contracts;

namespace ParcelFlow.Api.Endpoints;

public sealed class CustomerEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/customers").WithTags("Customers");

        group.MapGet("/", async (
            string? search,
            bool? isActive,
            string? sortBy,
            string? sortDir,
            int? page,
            int? pageSize,
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(
                    new GetCustomersQuery(search, isActive, sortBy, sortDir, page ?? 1, pageSize ?? ListQueryParams.DefaultPageSize),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersRead);

        group.MapGet("/{customerId:guid}", async (
            CustomerId customerId,
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetCustomerByIdQuery(customerId), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersRead);

        group.MapPost("/", async (
            CreateCustomerRequest body,
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await commands.Send(
                    new CreateCustomerCommand(
                        body.Code,
                        body.Name,
                        body.Email,
                        body.Phone,
                        body.AddressLine1,
                        body.City,
                        body.PostalCode,
                        body.Country,
                        body.IsActive,
                        body.Nip,
                        body.ContactPerson),
                    cancellationToken),
                created => Results.Created(ApiLocations.V1($"customers/{created.Id}"), created)))
            .RequireAuthorization(Permissions.OrdersCreate)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);

        group.MapPut("/{customerId:guid}", async (
            CustomerId customerId,
            UpdateCustomerRequest body,
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await commands.Send(
                    new UpdateCustomerCommand(
                        customerId,
                        body.Code,
                        body.Name,
                        body.Email,
                        body.Phone,
                        body.AddressLine1,
                        body.City,
                        body.PostalCode,
                        body.Country,
                        body.IsActive,
                        body.Nip,
                        body.ContactPerson),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersCreate)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);
    }
}
