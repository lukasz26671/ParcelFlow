using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Conveyors;

public sealed record AssignPackageSortingCommand(PackageId PackageId, SortingZoneId SortingZoneId)
    : ICommand<AssignPackageSortingResultDto>;
