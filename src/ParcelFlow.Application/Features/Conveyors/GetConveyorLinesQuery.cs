using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Conveyors;

public sealed record GetConveyorLinesQuery : IQuery<IReadOnlyList<ConveyorLineListItemDto>>;
