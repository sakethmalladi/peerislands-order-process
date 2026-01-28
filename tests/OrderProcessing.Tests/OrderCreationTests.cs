using OrderProcessing.Domain.Enums;

namespace OrderProcessing.Tests;

public class OrderCreationTests
{
    [Fact]
    public async Task CreateOrder_WithValidData_ShouldSucceed()
    {
        var context = TestHelper.CreateDbContext();
        var service = TestHelper.CreateService(context);

        var order = await service.CreateOrderAsync("customer-1", new()
        {
            new() { ProductId = "product-1", Quantity = 2, UnitPrice = 15.50m }
        });

        Assert.NotEqual(Guid.Empty, order.Id);
        Assert.Equal("customer-1", order.CustomerId);
        Assert.Equal(OrderStatus.PENDING, order.Status);
        Assert.Single(order.Items);
        Assert.Equal("product-1", order.Items[0].ProductId);
        Assert.Equal(2, order.Items[0].Quantity);
        Assert.Equal(15.50m, order.Items[0].UnitPrice);
    }

    [Fact]
    public async Task CreateOrder_WithMultipleItems_ShouldSucceed()
    {
        var context = TestHelper.CreateDbContext();
        var service = TestHelper.CreateService(context);

        var order = await service.CreateOrderAsync("customer-1", new()
        {
            new() { ProductId = "product-1", Quantity = 1, UnitPrice = 10.00m },
            new() { ProductId = "product-2", Quantity = 3, UnitPrice = 25.00m }
        });

        Assert.Equal(2, order.Items.Count);
    }

    [Fact]
    public async Task CreateOrder_ShouldPersistToDatabase()
    {
        var context = TestHelper.CreateDbContext();
        var service = TestHelper.CreateService(context);

        var order = await service.CreateOrderAsync("customer-1", new()
        {
            new() { ProductId = "product-1", Quantity = 1, UnitPrice = 10.00m }
        });

        var retrieved = await service.GetOrderByIdAsync(order.Id);

        Assert.NotNull(retrieved);
        Assert.Equal(order.Id, retrieved!.Id);
        Assert.Equal("customer-1", retrieved.CustomerId);
        Assert.Single(retrieved.Items);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateOrder_WithInvalidCustomerId_ShouldThrow(string? customerId)
    {
        var context = TestHelper.CreateDbContext();
        var service = TestHelper.CreateService(context);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateOrderAsync(customerId!, new()
            {
                new() { ProductId = "product-1", Quantity = 1, UnitPrice = 10.00m }
            }));
    }

    [Fact]
    public async Task CreateOrder_WithEmptyItems_ShouldThrow()
    {
        var context = TestHelper.CreateDbContext();
        var service = TestHelper.CreateService(context);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateOrderAsync("customer-1", new()));
    }

    [Fact]
    public async Task CreateOrder_WithNullItems_ShouldThrow()
    {
        var context = TestHelper.CreateDbContext();
        var service = TestHelper.CreateService(context);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateOrderAsync("customer-1", null!));
    }
}
