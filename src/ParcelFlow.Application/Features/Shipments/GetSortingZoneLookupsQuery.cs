using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Shipments;

public sealed record GetSortingZoneLookupsQuery : IQuery<IReadOnlyList<SortingZoneLookupDto>>;
