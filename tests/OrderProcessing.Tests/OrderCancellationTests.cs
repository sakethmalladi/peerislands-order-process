using Microsoft.EntityFrameworkCore;
using OrderProcessing.Application.Services;
using OrderProcessing.Domain.Enums;
using OrderProcessing.Infrastructure.Data;

namespace OrderProcessing.Tests;

public class OrderCancellationTests
{
    private static OrderDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<OrderDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new OrderDbContext(options);
    }

    [Fact]
    public async Task CancelOrder_WhenStatusIsPending_ShouldSucceed()
    {
        var context = CreateDbContext();
        var service = new OrderService(context);

        var order = await service.CreateOrderAsync("customer-1", new()
        {
            new() { ProductId = "product-1", Quantity = 1, UnitPrice = 10.00m }
        });

        var cancelled = await service.CancelOrderAsync(order.Id);

        Assert.Equal(OrderStatus.CANCELLED, cancelled.Status);
    }

    [Theory]
    [InlineData(OrderStatus.PROCESSING)]
    [InlineData(OrderStatus.SHIPPED)]
    [InlineData(OrderStatus.DELIVERED)]
    [InlineData(OrderStatus.CANCELLED)]
    public async Task CancelOrder_WhenStatusIsNotPending_ShouldThrow(OrderStatus initialStatus)
    {
        var context = CreateDbContext();
        var service = new OrderService(context);

        var order = await service.CreateOrderAsync("customer-1", new()
        {
            new() { ProductId = "product-1", Quantity = 1, UnitPrice = 10.00m }
        });

        // Manually set status to simulate a non-PENDING state
        order.Status = initialStatus;
        await context.SaveChangesAsync();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CancelOrderAsync(order.Id));
    }

    [Fact]
    public async Task CancelOrder_WhenOrderDoesNotExist_ShouldThrowNotFound()
    {
        var context = CreateDbContext();
        var service = new OrderService(context);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.CancelOrderAsync(Guid.NewGuid()));
    }
}
