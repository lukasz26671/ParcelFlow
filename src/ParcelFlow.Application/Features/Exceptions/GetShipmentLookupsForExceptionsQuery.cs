using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Exceptions;

public sealed record GetShipmentLookupsForExceptionsQuery : IQuery<IReadOnlyList<ShipmentLookupDto>>;
