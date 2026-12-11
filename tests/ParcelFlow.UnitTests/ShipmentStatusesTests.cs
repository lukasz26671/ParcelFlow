using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Shipments;

namespace ParcelFlow.UnitTests;

public class ShipmentStatusesTests
{
    [Fact]
    public void Active_set_drives_sql_filter_from_enum_names()
    {
        Assert.Contains(ShipmentStatus.Created, ShipmentStatuses.Active);
        Assert.Contains(ShipmentStatus.HandedOver, ShipmentStatuses.Active);
        Assert.Contains(ShipmentStatus.InTransit, ShipmentStatuses.Active);
        Assert.DoesNotContain(ShipmentStatus.Delivered, ShipmentStatuses.Active);
        Assert.Equal("[Status] IN (N'Created', N'HandedOver', N'InTransit')", ShipmentStatuses.SqlActiveFilter);
    }
}
