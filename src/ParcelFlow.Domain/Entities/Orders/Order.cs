using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities.Auditing;
using ParcelFlow.Domain.Entities.Customers;
using ParcelFlow.Domain.Entities.Packages;
using ParcelFlow.Domain.Fulfillment;

namespace ParcelFlow.Domain.Entities.Orders;

public sealed class Order : AuditableEntity
{
    private Order()
    {
    }

    public OrderId Id { get; private set; }
    public string OrderNumber { get; private set; } = string.Empty;
    public CustomerId CustomerId { get; private set; }
    public string CustomerCodeSnapshot { get; private set; } = string.Empty;
    public string CustomerNameSnapshot { get; private set; } = string.Empty;
    public string? CustomerEmailSnapshot { get; private set; }
    public string? CustomerPhoneSnapshot { get; private set; }
    public string? CustomerAddressLine1Snapshot { get; private set; }
    public string? CustomerCitySnapshot { get; private set; }
    public string? CustomerPostalCodeSnapshot { get; private set; }
    public string? CustomerCountrySnapshot { get; private set; }
    public string? CustomerNipSnapshot { get; private set; }
    public string? CustomerContactPersonSnapshot { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Received;
    public OrderPriority Priority { get; private set; } = OrderPriority.Normal;
    public SaleType SaleType { get; private set; } = SaleType.Receipt;
    public DiscountType? DiscountType { get; private set; }
    public decimal? DiscountValue { get; private set; }
    public DateTimeOffset OrderedAtUtc { get; private set; }
    public DateOnly? RequestedDeliveryDate { get; private set; }
    public string? Notes { get; private set; }
    public string? RecipientName { get; private set; }
    public string? RecipientPhone { get; private set; }
    public string? DeliveryAddressLine1 { get; private set; }
    public string? DeliveryCity { get; private set; }
    public string? DeliveryPostalCode { get; private set; }
    public string? DeliveryCountry { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public Customer Customer { get; private set; } = null!;
    public ICollection<OrderItem> Items { get; private set; } = new List<OrderItem>();
    public ICollection<Package> Packages { get; private set; } = new List<Package>();

    public static Order Create(
        CustomerId customerId,
        string orderNumber,
        DateTimeOffset orderedAtUtc,
        string? notes,
        OrderStatus status = OrderStatus.Received,
        OrderId? id = null,
        OrderPriority priority = OrderPriority.Normal,
        DateOnly? requestedDeliveryDate = null,
        string? recipientName = null,
        string? recipientPhone = null,
        string? deliveryAddressLine1 = null,
        string? deliveryCity = null,
        string? deliveryPostalCode = null,
        string? deliveryCountry = null,
        DiscountType? discountType = null,
        decimal? discountValue = null,
        SaleType saleType = SaleType.Receipt)
    {
        var order = new Order
        {
            Id = id ?? OrderId.New(),
            CustomerId = customerId,
            OrderNumber = orderNumber,
            OrderedAtUtc = orderedAtUtc,
            Notes = notes,
            Status = status,
            SaleType = saleType,
        };

        order.SetDeliveryPlan(
            priority,
            requestedDeliveryDate,
            recipientName,
            recipientPhone,
            deliveryAddressLine1,
            deliveryCity,
            deliveryPostalCode,
            deliveryCountry);
        order.SetDiscount(discountType, discountValue);

        return order;
    }

    public void SetDeliveryPlan(
        OrderPriority priority,
        DateOnly? requestedDeliveryDate,
        string? recipientName,
        string? recipientPhone,
        string? deliveryAddressLine1,
        string? deliveryCity,
        string? deliveryPostalCode,
        string? deliveryCountry)
    {
        Priority = priority;
        RequestedDeliveryDate = requestedDeliveryDate;
        RecipientName = NormalizeOptional(recipientName);
        RecipientPhone = NormalizeOptional(recipientPhone);
        DeliveryAddressLine1 = NormalizeOptional(deliveryAddressLine1);
        DeliveryCity = NormalizeOptional(deliveryCity);
        DeliveryPostalCode = NormalizeOptional(deliveryPostalCode);
        DeliveryCountry = NormalizeOptional(deliveryCountry);
    }

    /// <summary>Copies the customer profile once when the order is created.</summary>
    public void CaptureCustomerSnapshot(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);
        if (!string.IsNullOrEmpty(CustomerCodeSnapshot) || !string.IsNullOrEmpty(CustomerNameSnapshot))
        {
            throw new InvalidOperationException("Customer snapshot has already been captured for this order.");
        }

        CustomerCodeSnapshot = customer.Code;
        CustomerNameSnapshot = customer.Name;
        CustomerEmailSnapshot = customer.Email;
        CustomerPhoneSnapshot = customer.Phone;
        CustomerAddressLine1Snapshot = customer.AddressLine1;
        CustomerCitySnapshot = customer.City;
        CustomerPostalCodeSnapshot = customer.PostalCode;
        CustomerCountrySnapshot = customer.Country;
        CustomerNipSnapshot = customer.Nip;
        CustomerContactPersonSnapshot = customer.ContactPerson;
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    public decimal CalculateDiscountAmount(decimal subtotal) =>
        DiscountCalculator.CalculateAmount(subtotal, DiscountType, DiscountValue);

    public void SetDiscount(DiscountType? discountType, decimal? discountValue)
    {
        DiscountType = discountType;
        DiscountValue = discountValue;
    }

    public void UpdateNotes(string? notes) => Notes = notes;

    public void SetSaleType(SaleType saleType) => SaleType = saleType;

    public void Rename(string orderNumber) => OrderNumber = orderNumber;

    public void SetStatus(OrderStatus status) => Status = status;

    public void UpdateFrom(Order source)
    {
        ArgumentNullException.ThrowIfNull(source);
        Rename(source.OrderNumber);
        UpdateNotes(source.Notes);
        SetStatus(source.Status);
        SetDeliveryPlan(
            source.Priority,
            source.RequestedDeliveryDate,
            source.RecipientName,
            source.RecipientPhone,
            source.DeliveryAddressLine1,
            source.DeliveryCity,
            source.DeliveryPostalCode,
            source.DeliveryCountry);
        SetDiscount(source.DiscountType, source.DiscountValue);
        SaleType = source.SaleType;
    }

    public Result<Order> ApplyPackingProgress(IReadOnlyDictionary<OrderItemId, int> packedByLine)
    {
        ArgumentNullException.ThrowIfNull(packedByLine);

        if (!FulfillmentRules.CanPackOrder(Status))
        {
            return Error.BusinessRule(
                FulfillmentRules.PackOrderBlockedReason(Status),
                ErrorCodes.OrderPackNotAllowed);
        }

        if (Status == OrderStatus.Received)
        {
            Status = OrderStatus.Packing;
        }

        var fullyPacked = Items.Count > 0 && Items.All(item =>
            packedByLine.TryGetValue(item.Id, out var packed) && packed >= item.Quantity);

        if (fullyPacked)
        {
            Status = OrderStatus.Packed;
        }

        return this;
    }

    public void MarkShippedIfComplete(bool allPackagesShipped)
    {
        if (allPackagesShipped)
        {
            Status = OrderStatus.Shipped;
        }
    }
}
