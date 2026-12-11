using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Api.Endpoints.Contracts;

public sealed record AssignPackageSortingRequest(PackageId PackageId, SortingZoneId SortingZoneId);
