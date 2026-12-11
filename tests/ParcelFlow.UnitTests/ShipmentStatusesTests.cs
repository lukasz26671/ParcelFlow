using ParcelFlow.Domain.Entities.Shipments;

namespace ParcelFlow.UnitTests;

public class ShipmentStatusesTests
{
    [Fact]
    public void Active_set_drives_sql_filter_from_dictionary_status_ids()
    {
        Assert.Contains(ShipmentStatus.Created, ShipmentStatuses.Active);
        Assert.Contains(ShipmentStatus.HandedOver, ShipmentStatuses.Active);
        Assert.Contains(ShipmentStatus.InTransit, ShipmentStatuses.Active);
        Assert.DoesNotContain(ShipmentStatus.Delivered, ShipmentStatuses.Active);
        Assert.Equal("[StatusId] IN (3000, 3001, 3002)", ShipmentStatuses.SqlActiveFilter);
    }
}
