using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Domain.Entities.Warehouse;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Conveyors;

public sealed record SetConveyorLineStatusCommand(ConveyorLineId ConveyorLineId, ConveyorLineStatus Status)
    : ICommand<ConveyorLineListItemDto>;
