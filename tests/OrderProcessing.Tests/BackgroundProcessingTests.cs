using Microsoft.EntityFrameworkCore;
using OrderProcessing.Application.Services;
using OrderProcessing.Domain.Enums;
using OrderProcessing.Infrastructure.Data;

namespace OrderProcessing.Tests;

public class BackgroundProcessingTests
{
    private static OrderDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<OrderDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new OrderDbContext(options);
    }

    [Fact]
    public async Task ProcessPendingOrders_ShouldUpdatePendingToProcessing()
    {
        var context = CreateDbContext();
        var service = new OrderService(context);

        var order1 = await service.CreateOrderAsync("customer-1", new()
        {
            new() { ProductId = "product-1", Quantity = 1, UnitPrice = 10.00m }
        });

        var order2 = await service.CreateOrderAsync("customer-2", new()
        {
            new() { ProductId = "product-2", Quantity = 2, UnitPrice = 20.00m }
        });

        await service.ProcessPendingOrdersAsync();

        var updated1 = await service.GetOrderByIdAsync(order1.Id);
        var updated2 = await service.GetOrderByIdAsync(order2.Id);

        Assert.Equal(OrderStatus.PROCESSING, updated1!.Status);
        Assert.Equal(OrderStatus.PROCESSING, updated2!.Status);
    }

    [Fact]
    public async Task ProcessPendingOrders_ShouldNotAffectNonPendingOrders()
    {
        var context = CreateDbContext();
        var service = new OrderService(context);

        var order = await service.CreateOrderAsync("customer-1", new()
        {
            new() { ProductId = "product-1", Quantity = 1, UnitPrice = 10.00m }
        });

        // Move to PROCESSING, then SHIPPED
        await service.UpdateOrderStatusAsync(order.Id, OrderStatus.PROCESSING);
        await service.UpdateOrderStatusAsync(order.Id, OrderStatus.SHIPPED);

        await service.ProcessPendingOrdersAsync();

        var result = await service.GetOrderByIdAsync(order.Id);
        Assert.Equal(OrderStatus.SHIPPED, result!.Status);
    }

    [Fact]
    public async Task ProcessPendingOrders_WithNoPendingOrders_ShouldDoNothing()
    {
        var context = CreateDbContext();
        var service = new OrderService(context);

        // No orders exist — should complete without error
        await service.ProcessPendingOrdersAsync();
    }
}
