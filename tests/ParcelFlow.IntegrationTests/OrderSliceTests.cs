using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Ids;
using ParcelFlow.Infrastructure.Persistence;

namespace ParcelFlow.IntegrationTests;

[Collection("sqlserver")]
public sealed class OrderSliceTests : IClassFixture<WebApplicationFactory<Program>>
{
    

    private readonly HttpClient _client;
    private readonly SqlServerFixture _sql;

    public OrderSliceTests(WebApplicationFactory<Program> factory, SqlServerFixture sql)
    {
        _sql = sql;
        Assert.True(_sql.IsAvailable, "SQL Server is required for order slice tests.");

        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("environment", "Development");
            builder.UseSetting("Database:MigrateOnStartup", "true");
            builder.UseSetting("ConnectionStrings:ParcelFlow", _sql.ConnectionString!);
        }).CreateClient();
    }

    [Fact]
    public async Task List_orders_returns_seeded_demo_order()
    {
        using var response = await _client.GetAsync("/api/v1/orders");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var page = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        var orders = page.GetProperty("items").EnumerateArray().ToArray();
        var seeded = Assert.Single(orders, o => o.GetProperty("orderNumber").GetString() == "ZAM-2026-000001");
        using var detailResponse = await _client.GetAsync($"/api/v1/orders/{seeded.GetProperty("id").GetGuid()}");
        Assert.Equal(HttpStatusCode.OK, detailResponse.StatusCode);
        var detail = await detailResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        Assert.Equal("K00001", detail.GetProperty("customerCode").GetString());
        Assert.Equal("Nordic Trade Sp. z o.o.", detail.GetProperty("customerName").GetString());
        Assert.Equal("RTR-AX1800", detail.GetProperty("items")[0].GetProperty("productSku").GetString());
    }

    [Fact]
    public async Task Create_order_persists_order_and_items()
    {
        await using var customerDb = _sql.CreateContext();
        var customerProfile = await customerDb.Customers.FindAsync(DemoDataSeeder.CustomerId);
        Assert.NotNull(customerProfile);

        var orderNumber = $"ORD-T-{Guid.NewGuid():N}"[..20].ToUpperInvariant();
        var payload = new
        {
            customerId = DemoDataSeeder.CustomerId,
            orderNumber,
            notes = "Phase 8 integration",
            items = new[]
            {
                new { productId = DemoDataSeeder.ProductId, quantity = 3 },
            },
        };

        using var createResponse = await _client.PostAsJsonAsync("/api/v1/orders", payload, TestJson.Options);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        Assert.Equal(orderNumber, created.GetProperty("orderNumber").GetString());
        Assert.Equal(3, created.GetProperty("items")[0].GetProperty("quantity").GetInt32());
        Assert.Equal(749.97m, created.GetProperty("totalAmount").GetDecimal());
        Assert.Equal("Normal", created.GetProperty("priority").GetString());
        Assert.Null(created.GetProperty("requestedDeliveryDate").GetString());
        Assert.Equal(customerProfile.Name, created.GetProperty("recipientName").GetString());
        Assert.Equal(customerProfile.Phone, created.GetProperty("recipientPhone").GetString());
        Assert.Equal(customerProfile.AddressLine1, created.GetProperty("deliveryAddressLine1").GetString());
        Assert.Equal(customerProfile.City, created.GetProperty("deliveryCity").GetString());
        Assert.Equal(customerProfile.PostalCode, created.GetProperty("deliveryPostalCode").GetString());
        Assert.Equal(customerProfile.Country, created.GetProperty("deliveryCountry").GetString());

        var orderId = OrderId.From(created.GetProperty("id").GetGuid());
        using var getResponse = await _client.GetAsync($"/api/v1/orders/{orderId}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var extraSku = $"ADD-{Guid.NewGuid():N}"[..12].ToUpperInvariant();
        using var productResponse = await _client.PostAsJsonAsync("/api/v1/products", new
        {
            sku = extraSku,
            name = "Discounted add-on",
            productCategoryIds = new[] { DemoDataSeeder.CategoryId },
            unitPrice = 50m,
            weightKg = 0.25m,
            isActive = true,
        }, TestJson.Options);
        Assert.Equal(HttpStatusCode.Created, productResponse.StatusCode);
        var extraProductId = (await productResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options))
            .GetProperty("id").GetGuid();

        using var addItemResponse = await _client.PostAsJsonAsync($"/api/v1/orders/{orderId}/items", new
        {
            productId = extraProductId,
            quantity = 2,
            discountType = "FixedAmount",
            discountValue = 5m,
        }, TestJson.Options);
        Assert.Equal(HttpStatusCode.OK, addItemResponse.StatusCode);
        var updatedOrder = await addItemResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        Assert.Equal(844.97m, updatedOrder.GetProperty("totalAmount").GetDecimal());
        var discountedItem = updatedOrder.GetProperty("items").EnumerateArray()
            .Single(item => item.GetProperty("productSku").GetString() == extraSku);
        Assert.Equal(5m, discountedItem.GetProperty("discountAmount").GetDecimal());
        Assert.Equal(95m, discountedItem.GetProperty("lineTotal").GetDecimal());

        await using var db = _sql.CreateContext();
        var persisted = await db.Orders.FindAsync(orderId);
        Assert.NotNull(persisted);
        Assert.Equal(orderNumber, persisted.OrderNumber);
        Assert.Equal(OrderPriority.Normal, persisted.Priority);
        Assert.Equal(2, db.OrderItems.Count(i => i.OrderId == orderId));
    }

    [Fact]
    public async Task Order_delivery_snapshot_uses_overrides_and_survives_customer_profile_changes()
    {
        var customerCode = $"ORDC-{Guid.NewGuid():N}"[..12].ToUpperInvariant();
        var customerPayload = new
        {
            code = customerCode,
            name = "Snapshot Customer",
            email = "snapshot@parcelflow.local",
            phone = "+48 500 123 456",
            addressLine1 = "Customer Street 1",
            city = "Gdańsk",
            postalCode = "80-001",
            country = "PL",
            contactPerson = "Profile Contact",
            isActive = true,
        };

        using var customerResponse = await _client.PostAsJsonAsync(
            "/api/v1/customers", customerPayload, TestJson.Options);
        Assert.Equal(HttpStatusCode.Created, customerResponse.StatusCode);
        var customer = await customerResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        var customerId = customer.GetProperty("id").GetGuid();

        var productSku = $"SNAP-{Guid.NewGuid():N}"[..16].ToUpperInvariant();
        using var productResponse = await _client.PostAsJsonAsync("/api/v1/products", new
        {
            sku = productSku,
            name = "Snapshot product",
            productCategoryIds = new[] { DemoDataSeeder.CategoryId },
            unitPrice = 249.99m,
            vat = 23,
            weightKg = 0.4m,
            isActive = true,
        }, TestJson.Options);
        Assert.Equal(HttpStatusCode.Created, productResponse.StatusCode);
        var createdProduct = await productResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        var productId = createdProduct.GetProperty("id").GetGuid();

        var orderNumber = $"ORD-S-{Guid.NewGuid():N}"[..20].ToUpperInvariant();
        var orderPayload = new
        {
            customerId,
            orderNumber,
            priority = "High",
            requestedDeliveryDate = "2026-12-30",
            discountType = "FixedAmount",
            discountValue = 10m,
            deliveryAddressLine1 = "Order Street 9",
            items = new[]
            {
                new
                {
                    productId,
                    quantity = 1,
                    discountType = "Percentage",
                    discountValue = 10m,
                },
            },
        };

        using var orderResponse = await _client.PostAsJsonAsync(
            "/api/v1/orders", orderPayload, TestJson.Options);
        Assert.Equal(HttpStatusCode.Created, orderResponse.StatusCode);
        var created = await orderResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        var orderId = OrderId.From(created.GetProperty("id").GetGuid());
        Assert.Equal("Snapshot Customer", created.GetProperty("customerName").GetString());
        Assert.Equal(customerCode, created.GetProperty("customerCode").GetString());
        Assert.Equal("High", created.GetProperty("priority").GetString());
        Assert.Equal("2026-12-30", created.GetProperty("requestedDeliveryDate").GetString());
        Assert.Equal(DiscountType.FixedAmount, Enum.Parse<DiscountType>(created.GetProperty("discountType").GetString()!));
        Assert.Equal(10m, created.GetProperty("discountValue").GetDecimal());
        Assert.Equal(10m, created.GetProperty("discountAmount").GetDecimal());
        Assert.Equal(214.99m, created.GetProperty("totalAmount").GetDecimal());
        Assert.Equal(DiscountType.Percentage, Enum.Parse<DiscountType>(
            created.GetProperty("items")[0].GetProperty("discountType").GetString()!));
        Assert.Equal(25m, created.GetProperty("items")[0].GetProperty("discountAmount").GetDecimal());
        Assert.Equal("Profile Contact", created.GetProperty("recipientName").GetString());
        Assert.Equal("+48500123456", created.GetProperty("recipientPhone").GetString());
        Assert.Equal("Order Street 9", created.GetProperty("deliveryAddressLine1").GetString());
        Assert.Equal("Gdańsk", created.GetProperty("deliveryCity").GetString());
        Assert.Equal("80-001", created.GetProperty("deliveryPostalCode").GetString());
        Assert.Equal("PL", created.GetProperty("deliveryCountry").GetString());

        var updatedCustomerPayload = new
        {
            code = customerCode,
            name = "Changed Customer",
            email = "updated@parcelflow.local",
            phone = "+48 500 987 654",
            addressLine1 = "Changed Street 7",
            city = "Poznań",
            postalCode = "60-001",
            country = "DE",
            contactPerson = "Updated Contact",
            isActive = true,
        };
        using var updateCustomerResponse = await _client.PutAsJsonAsync(
            $"/api/v1/customers/{customerId}", updatedCustomerPayload, TestJson.Options);
        Assert.Equal(HttpStatusCode.OK, updateCustomerResponse.StatusCode);

        await using (var productDb = _sql.CreateContext())
        {
            var productProfile = await productDb.Products.SingleAsync(p => p.Sku == productSku);
            productProfile.UpdateDetails(
                $"{productSku}-CHANGED",
                "Changed product name",
                999.99m,
                ParcelFlow.Domain.Entities.Orders.Vat.Zero,
                productProfile.WeightKg,
                productProfile.Description,
                productProfile.Barcode,
                productProfile.LengthCm,
                productProfile.WidthCm,
                productProfile.HeightCm);
            await productDb.SaveChangesAsync();
        }

        using var getResponse = await _client.GetAsync($"/api/v1/orders/{orderId}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var persistedOrder = await getResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        Assert.Equal("Snapshot Customer", persistedOrder.GetProperty("customerName").GetString());
        Assert.Equal(customerCode, persistedOrder.GetProperty("customerCode").GetString());
        Assert.Equal("snapshot@parcelflow.local", persistedOrder.GetProperty("customerEmail").GetString());
        Assert.Equal("+48500123456", persistedOrder.GetProperty("customerPhone").GetString());
        Assert.Equal("Customer Street 1", persistedOrder.GetProperty("customerAddressLine1").GetString());
        Assert.Equal("Gdańsk", persistedOrder.GetProperty("customerCity").GetString());
        Assert.Equal("80-001", persistedOrder.GetProperty("customerPostalCode").GetString());
        Assert.Equal("PL", persistedOrder.GetProperty("customerCountry").GetString());
        var savedLine = persistedOrder.GetProperty("items")[0];
        Assert.Equal(productSku, savedLine.GetProperty("productSku").GetString());
        Assert.Equal("Snapshot product", savedLine.GetProperty("productName").GetString());
        Assert.Equal(249.99m, savedLine.GetProperty("unitPrice").GetDecimal());
        Assert.Equal(23, savedLine.GetProperty("vatPercent").GetInt32());
        Assert.Equal("Profile Contact", persistedOrder.GetProperty("recipientName").GetString());
        Assert.Equal("+48500123456", persistedOrder.GetProperty("recipientPhone").GetString());
        Assert.Equal("Order Street 9", persistedOrder.GetProperty("deliveryAddressLine1").GetString());
        Assert.Equal("Gdańsk", persistedOrder.GetProperty("deliveryCity").GetString());
        Assert.Equal("80-001", persistedOrder.GetProperty("deliveryPostalCode").GetString());
        Assert.Equal("PL", persistedOrder.GetProperty("deliveryCountry").GetString());

        using var refreshPriceResponse = await _client.PostAsync(
            $"/api/v1/orders/{orderId}/items/{savedLine.GetProperty("id").GetGuid()}/refresh-price",
            content: null);
        Assert.Equal(HttpStatusCode.OK, refreshPriceResponse.StatusCode);
        var refreshedOrder = await refreshPriceResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        var refreshedLine = refreshedOrder.GetProperty("items")[0];
        Assert.Equal(999.99m, refreshedLine.GetProperty("unitPrice").GetDecimal());
        Assert.Equal("Snapshot product", refreshedLine.GetProperty("productName").GetString());
        Assert.Equal(productSku, refreshedLine.GetProperty("productSku").GetString());
        Assert.Equal(23, refreshedLine.GetProperty("vatPercent").GetInt32());

        await using var db = _sql.CreateContext();
        var persisted = await db.Orders.FindAsync(orderId);
        Assert.NotNull(persisted);
        Assert.Equal(OrderPriority.High, persisted.Priority);
        Assert.Equal(new DateOnly(2026, 12, 30), persisted.RequestedDeliveryDate);
        Assert.Equal("Order Street 9", persisted.DeliveryAddressLine1);
    }

    [Fact]
    public async Task Update_order_saves_items_and_sale_type()
    {
        using var createResponse = await _client.PostAsJsonAsync("/api/v1/orders", new
        {
            customerId = DemoDataSeeder.CustomerId,
            orderNumber = $"ORD-U-{Guid.NewGuid():N}"[..20].ToUpperInvariant(),
            items = new[] { new { productId = DemoDataSeeder.ProductId, quantity = 1 } },
        }, TestJson.Options);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        var orderId = created.GetProperty("id").GetGuid();

        using var updateResponse = await _client.PutAsJsonAsync($"/api/v1/orders/{orderId}", new
        {
            saleType = "Net",
            items = new[] { new { productId = DemoDataSeeder.ProductId, quantity = 4 } },
        }, TestJson.Options);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        using var getResponse = await _client.GetAsync($"/api/v1/orders/{orderId}");
        var saved = await getResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        Assert.Equal("Net", saved.GetProperty("saleType").GetString());
        Assert.Equal(4, saved.GetProperty("items")[0].GetProperty("quantity").GetInt32());
    }

    [Fact]
    public async Task Create_order_duplicate_number_returns_conflict()
    {
        var payload = new
        {
            customerId = DemoDataSeeder.CustomerId,
            orderNumber = "ZAM-2026-000001",
            items = new[]
            {
                new { productId = DemoDataSeeder.ProductId, quantity = 1 },
            },
        };

        using var response = await _client.PostAsJsonAsync("/api/v1/orders", payload, TestJson.Options);
        var problem = await ReadProblem(response);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("order.number_conflict", problem.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(problem.GetProperty("traceId").GetString()));
    }

    [Fact]
    public async Task Create_order_missing_customer_returns_not_found()
    {
        var payload = new
        {
            customerId = Guid.Parse("99999999-9999-9999-9999-999999999999"),
            orderNumber = $"ORD-T-{Guid.NewGuid():N}"[..20],
            items = new[]
            {
                new { productId = DemoDataSeeder.ProductId, quantity = 1 },
            },
        };

        using var response = await _client.PostAsJsonAsync("/api/v1/orders", payload, TestJson.Options);
        var problem = await ReadProblem(response);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("customer.not_found", problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Create_order_validation_returns_field_errors()
    {
        var payload = new
        {
            customerId = Guid.Empty,
            orderNumber = "",
            items = Array.Empty<object>(),
        };

        using var response = await _client.PostAsJsonAsync("/api/v1/orders", payload, TestJson.Options);
        var problem = await ReadProblem(response);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("validation.failed", problem.GetProperty("code").GetString());
        Assert.True(problem.TryGetProperty("errors", out var errors));
        Assert.True(errors.EnumerateObject().Any());
    }

    [Fact]
    public async Task Get_missing_order_returns_not_found()
    {
        using var response = await _client.GetAsync($"/api/v1/orders/{Guid.NewGuid()}");
        var problem = await ReadProblem(response);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("order.not_found", problem.GetProperty("code").GetString());
    }

    private static async Task<JsonElement> ReadProblem(HttpResponseMessage response)
    {
        using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return document.RootElement.Clone();
    }
}
