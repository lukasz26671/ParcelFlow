using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Entities.Packages;
using ParcelFlow.Domain.Fulfillment;

namespace ParcelFlow.UnitTests;

public sealed class FulfillmentRulesTests
{
    [Theory]
    [InlineData(OrderStatus.Received, true)]
    [InlineData(OrderStatus.Packing, true)]
    [InlineData(OrderStatus.Packed, false)]
    [InlineData(OrderStatus.Shipped, false)]
    [InlineData(OrderStatus.Cancelled, false)]
    public void CanPackOrder_matches_lifecycle(OrderStatus status, bool expected) =>
        Assert.Equal(expected, FulfillmentRules.CanPackOrder(status));

    [Theory]
    [InlineData(PackageStatus.Created, true)]
    [InlineData(PackageStatus.Packed, true)]
    [InlineData(PackageStatus.Sorting, false)]
    [InlineData(PackageStatus.ReadyForHandover, false)]
    [InlineData(PackageStatus.Shipped, false)]
    [InlineData(PackageStatus.Exception, false)]
    public void CanSortPackage_only_before_handover(PackageStatus status, bool expected) =>
        Assert.Equal(expected, FulfillmentRules.CanSortPackage(status));

    [Theory]
    [InlineData(PackageStatus.ReadyForHandover, true)]
    [InlineData(PackageStatus.Packed, false)]
    [InlineData(PackageStatus.Sorting, false)]
    [InlineData(PackageStatus.Created, false)]
    [InlineData(PackageStatus.Shipped, false)]
    [InlineData(PackageStatus.Exception, false)]
    public void CanShipPackage_requires_ready_for_handover(PackageStatus status, bool expected) =>
        Assert.Equal(expected, FulfillmentRules.CanShipPackage(status));
}
