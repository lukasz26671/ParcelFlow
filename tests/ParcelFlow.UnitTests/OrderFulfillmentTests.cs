using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.UnitTests;

public sealed class OrderFulfillmentTests
{
    [Fact]
    public void ApplyPackingProgress_moves_received_to_packing()
    {
        var order = CreateOrder(OrderStatus.Received, quantity: 2);
        var result = order.ApplyPackingProgress(new Dictionary<OrderItemId, int>
        {
            [order.Items.First().Id] = 1,
        });

        Assert.True(result is Order);
        Assert.Equal(OrderStatus.Packing, order.Status);
    }

    [Fact]
    public void ApplyPackingProgress_marks_packed_when_lines_covered()
    {
        var order = CreateOrder(OrderStatus.Packing, quantity: 2);
        var itemId = order.Items.First().Id;

        var result = order.ApplyPackingProgress(new Dictionary<OrderItemId, int>
        {
            [itemId] = 2,
        });

        Assert.True(result is Order);
        Assert.Equal(OrderStatus.Packed, order.Status);
    }

    [Fact]
    public void ApplyPackingProgress_rejects_shipped_order()
    {
        var order = CreateOrder(OrderStatus.Shipped, quantity: 1);

        var result = order.ApplyPackingProgress(new Dictionary<OrderItemId, int>());

        Assert.True(result is Error error && error.Code == ErrorCodes.OrderPackNotAllowed);
        Assert.Equal(OrderStatus.Shipped, order.Status);
    }

    [Fact]
    public void MarkShippedIfComplete_sets_shipped_only_when_all_done()
    {
        var order = CreateOrder(OrderStatus.Packed, quantity: 1);
        order.MarkShippedIfComplete(allPackagesShipped: false);
        Assert.Equal(OrderStatus.Packed, order.Status);

        order.MarkShippedIfComplete(allPackagesShipped: true);
        Assert.Equal(OrderStatus.Shipped, order.Status);
    }

    private static Order CreateOrder(OrderStatus status, int quantity)
    {
        var orderId = OrderId.New();
        var itemId = OrderItemId.New();
        return new Order
        {
            Id = orderId,
            OrderNumber = "ORD-TEST",
            CustomerId = CustomerId.New(),
            Status = status,
            OrderedAtUtc = DateTimeOffset.UtcNow,
            Items =
            [
                new OrderItem
                {
                    Id = itemId,
                    OrderId = orderId,
                    ProductId = ProductId.New(),
                    Quantity = quantity,
                    UnitPrice = 10m,
                },
            ],
        };
    }
}
