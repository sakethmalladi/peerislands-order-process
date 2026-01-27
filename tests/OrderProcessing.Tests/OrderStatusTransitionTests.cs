using Microsoft.EntityFrameworkCore;
using OrderProcessing.Application.Services;
using OrderProcessing.Domain.Enums;
using OrderProcessing.Infrastructure.Data;

namespace OrderProcessing.Tests;

public class OrderStatusTransitionTests
{
    private static OrderDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<OrderDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new OrderDbContext(options);
    }

    [Theory]
    [InlineData(OrderStatus.PENDING, OrderStatus.PROCESSING)]
    [InlineData(OrderStatus.PROCESSING, OrderStatus.SHIPPED)]
    [InlineData(OrderStatus.SHIPPED, OrderStatus.DELIVERED)]
    [InlineData(OrderStatus.PENDING, OrderStatus.CANCELLED)]
    public async Task UpdateStatus_ValidTransition_ShouldSucceed(OrderStatus from, OrderStatus to)
    {
        var context = CreateDbContext();
        var service = new OrderService(context);

        var order = await service.CreateOrderAsync("customer-1", new()
        {
            new() { ProductId = "product-1", Quantity = 1, UnitPrice = 10.00m }
        });

        // Set to the 'from' status
        order.Status = from;
        await context.SaveChangesAsync();

        var updated = await service.UpdateOrderStatusAsync(order.Id, to);

        Assert.Equal(to, updated.Status);
    }

    [Theory]
    [InlineData(OrderStatus.PENDING, OrderStatus.SHIPPED)]
    [InlineData(OrderStatus.PENDING, OrderStatus.DELIVERED)]
    [InlineData(OrderStatus.PROCESSING, OrderStatus.PENDING)]
    [InlineData(OrderStatus.PROCESSING, OrderStatus.DELIVERED)]
    [InlineData(OrderStatus.PROCESSING, OrderStatus.CANCELLED)]
    [InlineData(OrderStatus.SHIPPED, OrderStatus.PENDING)]
    [InlineData(OrderStatus.SHIPPED, OrderStatus.PROCESSING)]
    [InlineData(OrderStatus.SHIPPED, OrderStatus.CANCELLED)]
    [InlineData(OrderStatus.DELIVERED, OrderStatus.PENDING)]
    [InlineData(OrderStatus.DELIVERED, OrderStatus.PROCESSING)]
    [InlineData(OrderStatus.DELIVERED, OrderStatus.SHIPPED)]
    [InlineData(OrderStatus.DELIVERED, OrderStatus.CANCELLED)]
    [InlineData(OrderStatus.CANCELLED, OrderStatus.PENDING)]
    [InlineData(OrderStatus.CANCELLED, OrderStatus.PROCESSING)]
    [InlineData(OrderStatus.CANCELLED, OrderStatus.SHIPPED)]
    [InlineData(OrderStatus.CANCELLED, OrderStatus.DELIVERED)]
    public async Task UpdateStatus_InvalidTransition_ShouldThrow(OrderStatus from, OrderStatus to)
    {
        var context = CreateDbContext();
        var service = new OrderService(context);

        var order = await service.CreateOrderAsync("customer-1", new()
        {
            new() { ProductId = "product-1", Quantity = 1, UnitPrice = 10.00m }
        });

        order.Status = from;
        await context.SaveChangesAsync();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UpdateOrderStatusAsync(order.Id, to));
    }
}
