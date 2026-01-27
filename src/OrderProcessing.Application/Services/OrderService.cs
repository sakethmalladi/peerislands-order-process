using Microsoft.EntityFrameworkCore;
using OrderProcessing.Domain.Interfaces;
using OrderProcessing.Domain.Entities;
using OrderProcessing.Domain.Enums;
using OrderProcessing.Infrastructure.Data;

namespace OrderProcessing.Application.Services;

public class OrderService : IOrderService
{
    private readonly OrderDbContext _context;

    private static readonly Dictionary<OrderStatus, List<OrderStatus>> ValidTransitions = new()
    {
        { OrderStatus.PENDING, new List<OrderStatus> { OrderStatus.PROCESSING, OrderStatus.CANCELLED } },
        { OrderStatus.PROCESSING, new List<OrderStatus> { OrderStatus.SHIPPED } },
        { OrderStatus.SHIPPED, new List<OrderStatus> { OrderStatus.DELIVERED } },
        { OrderStatus.DELIVERED, new List<OrderStatus>() },
        { OrderStatus.CANCELLED, new List<OrderStatus>() }
    };

    public OrderService(OrderDbContext context)
    {
        _context = context;
    }

    public async Task<Order> CreateOrderAsync(string customerId, List<OrderItem> items)
    {
        if (string.IsNullOrWhiteSpace(customerId))
            throw new ArgumentException("CustomerId is required.", nameof(customerId));

        if (items == null || items.Count == 0)
            throw new ArgumentException("At least one order item is required.", nameof(items));

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            Status = OrderStatus.PENDING,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Items = items.Select(i => new OrderItem
            {
                Id = Guid.NewGuid(),
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return order;
    }

    public async Task<Order?> GetOrderByIdAsync(Guid orderId)
    {
        return await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId);
    }

    public async Task<List<Order>> GetAllOrdersAsync(OrderStatus? statusFilter = null)
    {
        var query = _context.Orders.Include(o => o.Items).AsQueryable();

        if (statusFilter.HasValue)
            query = query.Where(o => o.Status == statusFilter.Value);

        return await query.ToListAsync();
    }

    public async Task<Order> UpdateOrderStatusAsync(Guid orderId, OrderStatus newStatus)
    {
        var order = await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order == null)
            throw new KeyNotFoundException($"Order with ID '{orderId}' not found.");

        if (!IsValidTransition(order.Status, newStatus))
            throw new InvalidOperationException(
                $"Cannot transition from '{order.Status}' to '{newStatus}'.");

        order.Status = newStatus;
        order.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return order;
    }

    public async Task<Order> CancelOrderAsync(Guid orderId)
    {
        var order = await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order == null)
            throw new KeyNotFoundException($"Order with ID '{orderId}' not found.");

        if (order.Status != OrderStatus.PENDING)
            throw new InvalidOperationException(
                $"Cannot cancel order. Only PENDING orders can be cancelled. Current status: '{order.Status}'.");

        order.Status = OrderStatus.CANCELLED;
        order.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return order;
    }

    public async Task ProcessPendingOrdersAsync()
    {
        var pendingOrders = await _context.Orders
            .Where(o => o.Status == OrderStatus.PENDING)
            .ToListAsync();

        foreach (var order in pendingOrders)
        {
            order.Status = OrderStatus.PROCESSING;
            order.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
    }

    private static bool IsValidTransition(OrderStatus current, OrderStatus next)
    {
        return ValidTransitions.TryGetValue(current, out var allowed) && allowed.Contains(next);
    }
}
