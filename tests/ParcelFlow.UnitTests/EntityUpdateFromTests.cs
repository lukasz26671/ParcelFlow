using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Catalog;
using ParcelFlow.Domain.Entities.Customers;
using ParcelFlow.Domain.Entities.Exceptions;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Entities.Shipments;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.UnitTests;

public sealed class EntityUpdateFromTests
{
    [Fact]
    public void Customer_UpdateFrom_copies_mutable_profile_and_preserves_identity_and_created_at()
    {
        var id = CustomerId.New();
        var createdAt = DateTimeOffset.Parse("2026-01-01T08:00:00Z");
        var target = Customer.Create(
            "K00001",
            "Old Name",
            "old@example.com",
            "+48 111",
            "Old Street",
            "Old City",
            "00-001",
            "PL",
            isActive: true,
            createdAt,
            id);

        var source = Customer.Create(
            "K00002",
            "New Name",
            "new@example.com",
            "+48 222",
            "New Street",
            "New City",
            "00-002",
            "DE",
            isActive: false,
            DateTimeOffset.Parse("2026-06-01T08:00:00Z"),
            CustomerId.New(),
            nip: "  856 734 621-5  ",
            contactPerson: "  Jamie Doe  ");

        target.UpdateFrom(source);

        Assert.Equal(id, target.Id);
        Assert.Equal(createdAt, target.CreatedAtUtc);
        Assert.Null(target.CreatedById);
        Assert.Null(target.UpdatedAtUtc);
        Assert.Null(target.UpdatedById);
        Assert.Equal("K00002", target.Code);
        Assert.Equal("New Name", target.Name);
        Assert.Equal("new@example.com", target.Email);
        Assert.Equal("+48 222", target.Phone);
        Assert.Equal("New Street", target.AddressLine1);
        Assert.Equal("New City", target.City);
        Assert.Equal("00-002", target.PostalCode);
        Assert.Equal("DE", target.Country);
        Assert.Equal("8567346215", target.Nip);
        Assert.Equal("Jamie Doe", target.ContactPerson);
        Assert.False(target.IsActive);
    }

    [Fact]
    public void Product_UpdateFrom_copies_catalogue_fields_and_preserves_id_and_category()
    {
        var id = ProductId.New();
        var categoryId = ProductCategoryId.New();
        var target = Product.Create("OLD-SKU", "Old", [categoryId], 10m, Vat.Zero, 1m, isActive: true, id);
        var source = Product.Create(
            "NEW-SKU",
            "New",
            [ProductCategoryId.New()],
            25m,
            Vat.Zero,
            2.5m,
            isActive: false,
            description: "Updated description",
            barcode: "0123456789012",
            lengthCm: 12.5m,
            widthCm: 8m,
            heightCm: 4.25m);

        target.UpdateFrom(source);

        Assert.Equal(id, target.Id);
        Assert.Equal(categoryId, Assert.Single(target.CategoryLinks).ProductCategoryId);
        Assert.Equal("NEW-SKU", target.Sku);
        Assert.Equal("New", target.Name);
        Assert.Equal(25m, target.UnitPrice);
        Assert.Equal(2.5m, target.WeightKg);
        Assert.Equal("Updated description", target.Description);
        Assert.Equal("0123456789012", target.Barcode);
        Assert.Equal(12.5m, target.LengthCm);
        Assert.Equal(8m, target.WidthCm);
        Assert.Equal(4.25m, target.HeightCm);
        Assert.False(target.IsActive);
    }

    [Fact]
    public void Order_UpdateFrom_copies_number_notes_status_and_preserves_customer_and_ordered_at()
    {
        var id = OrderId.New();
        var customerId = CustomerId.New();
        var orderedAt = DateTimeOffset.Parse("2026-02-01T10:00:00Z");
        var target = Order.Create(customerId, "ZAM-OLD", orderedAt, "old notes", OrderStatus.Received, id);
        var source = Order.Create(
            CustomerId.New(),
            "ZAM-NEW",
            DateTimeOffset.Parse("2026-03-01T10:00:00Z"),
            "new notes",
            OrderStatus.Packed,
            priority: OrderPriority.Urgent,
            requestedDeliveryDate: new DateOnly(2026, 3, 10),
            recipientName: "  Alex Recipient  ",
            recipientPhone: "  +48 555 123  ",
            deliveryAddressLine1: "  New Street 10  ",
            deliveryCity: "  Kraków  ",
            deliveryPostalCode: "  30-001  ",
            deliveryCountry: "  PL  ",
            discountType: DiscountType.Percentage,
            discountValue: 5m);

        target.UpdateFrom(source);

        Assert.Equal(id, target.Id);
        Assert.Equal(customerId, target.CustomerId);
        Assert.Equal(orderedAt, target.OrderedAtUtc);
        Assert.Equal("ZAM-NEW", target.OrderNumber);
        Assert.Equal("new notes", target.Notes);
        Assert.Equal(OrderStatus.Packed, target.Status);
        Assert.Equal(OrderPriority.Urgent, target.Priority);
        Assert.Equal(new DateOnly(2026, 3, 10), target.RequestedDeliveryDate);
        Assert.Equal("Alex Recipient", target.RecipientName);
        Assert.Equal("+48 555 123", target.RecipientPhone);
        Assert.Equal("New Street 10", target.DeliveryAddressLine1);
        Assert.Equal("Kraków", target.DeliveryCity);
        Assert.Equal("30-001", target.DeliveryPostalCode);
        Assert.Equal("PL", target.DeliveryCountry);
        Assert.Equal(DiscountType.Percentage, target.DiscountType);
        Assert.Equal(5m, target.DiscountValue);
    }

    [Fact]
    public void ExceptionCase_UpdateFrom_copies_mutable_case_fields_and_preserves_links_and_opened_at()
    {
        var id = ExceptionCaseId.New();
        var packageId = PackageId.New();
        var shipmentId = ShipmentId.New();
        var employeeId = EmployeeId.New();
        var openedAt = DateTimeOffset.Parse("2026-02-02T11:00:00Z");
        var reasonId = ExceptionReasonCodeId.New();
        var target = ExceptionCase.Open(
            "WYJ-OLD",
            reasonId,
            "Old reason",
            openedAt,
            packageId,
            shipmentId,
            employeeId,
            "old notes",
            id);
        target.Resolve(DateTimeOffset.Parse("2026-02-03T11:00:00Z"));

        var source = ExceptionCase.Open(
            "WYJ-NEW",
            ExceptionReasonCodeId.New(),
            "New reason",
            DateTimeOffset.Parse("2026-04-01T11:00:00Z"),
            PackageId.New(),
            ShipmentId.New(),
            EmployeeId.New(),
            "new notes");

        target.UpdateFrom(source);

        Assert.Equal(id, target.Id);
        Assert.Equal(packageId, target.PackageId);
        Assert.Equal(shipmentId, target.ShipmentId);
        Assert.Equal(employeeId, target.AssignedEmployeeId);
        Assert.Equal(openedAt, target.OpenedAtUtc);
        Assert.Equal("WYJ-NEW", target.CaseNumber);
        Assert.Equal(source.ExceptionReasonCodeId, target.ExceptionReasonCodeId);
        Assert.Equal("New reason", target.Reason);
        Assert.Equal("new notes", target.Notes);
        Assert.Equal(ExceptionCaseStatus.Open, target.Status);
        Assert.Null(target.ResolvedAtUtc);
    }

    [Fact]
    public void Shipment_UpdateFrom_copies_tracking_zone_status_and_preserves_package_and_carrier()
    {
        var id = ShipmentId.New();
        var packageId = PackageId.New();
        var carrierId = CarrierId.New();
        var target = Shipment.Create("150000000001", packageId, carrierId, null, ShipmentStatus.Created, id);
        var source = Shipment.Create(
            "159999999999",
            PackageId.New(),
            CarrierId.New(),
            SortingZoneId.New(),
            ShipmentStatus.InTransit);

        target.UpdateFrom(source);

        Assert.Equal(id, target.Id);
        Assert.Equal(packageId, target.PackageId);
        Assert.Equal(carrierId, target.CarrierId);
        Assert.Equal("159999999999", target.TrackingNumber);
        Assert.Equal(source.SortingZoneId, target.SortingZoneId);
        Assert.Equal(ShipmentStatus.InTransit, target.Status);
    }

    [Fact]
    public void OrderItem_correctly_calculates_net_and_gross()
    {
        var orderId = OrderId.New();
        var productId = ProductId.New();

        var product = Product.Create(
            productId.ToString(),
            productId.ToString(),
            [],
            1.0m,
            Vat.Standard,
            1.0m,
            true,
            id: productId);

        var orderItem = OrderItem.Create(orderId, product, 5);

        Assert.Equal(orderItem.NetPrice, product.UnitPrice * orderItem.Quantity);
        Assert.Same(product, orderItem.Product);
        Assert.Equal(orderItem.GrossPrice, orderItem.NetPrice * (1m + orderItem.Product.Vat * 0.01m));
    }
}
