using Microsoft.EntityFrameworkCore;
using OrderProcessing.Application.Services;
using OrderProcessing.Infrastructure.Data;
using OrderProcessing.Infrastructure.Repositories;

namespace OrderProcessing.Tests;

public static class TestHelper
{
    public static OrderDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<OrderDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new OrderDbContext(options);
    }

    public static OrderService CreateService(OrderDbContext context)
    {
        var repository = new OrderRepository(context);
        return new OrderService(repository);
    }
}
