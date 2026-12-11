using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.UnitTests;

public sealed class PackageFulfillmentTests
{
    [Theory]
    [InlineData(PackageStatus.Packed)]
    [InlineData(PackageStatus.Created)]
    public void CompleteSorting_sets_ready_for_handover(PackageStatus status)
    {
        var package = CreatePackage(status);

        var result = package.CompleteSorting();

        Assert.True(result is Package);
        Assert.Equal(PackageStatus.ReadyForHandover, package.Status);
    }

    [Fact]
    public void CompleteSorting_rejects_already_ready()
    {
        var package = CreatePackage(PackageStatus.ReadyForHandover);

        var result = package.CompleteSorting();

        Assert.True(result is Error error && error.Code == ErrorCodes.PackageSortNotAllowed);
        Assert.Equal(PackageStatus.ReadyForHandover, package.Status);
    }

    [Fact]
    public void MarkShipped_requires_ready_for_handover()
    {
        var blocked = CreatePackage(PackageStatus.Packed);
        Assert.True(blocked.MarkShipped() is Error shipBlocked &&
                    shipBlocked.Code == ErrorCodes.PackageShipNotAllowed);

        var package = CreatePackage(PackageStatus.ReadyForHandover);
        Assert.True(package.MarkShipped() is Package);
        Assert.Equal(PackageStatus.Shipped, package.Status);
    }

    private static Package CreatePackage(PackageStatus status) => new()
    {
        Id = PackageId.New(),
        PackageNumber = "PAC-TEST",
        OrderId = OrderId.New(),
        PackageTypeId = PackageTypeId.New(),
        PackingStationId = PackingStationId.New(),
        PackedByEmployeeId = EmployeeId.New(),
        Status = status,
    };
}
