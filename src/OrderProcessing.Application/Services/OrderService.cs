using OrderProcessing.Domain.Interfaces;
using OrderProcessing.Domain.Entities;
using OrderProcessing.Domain.Enums;

namespace OrderProcessing.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;

    public OrderService(IOrderRepository repository)
    {
        _repository = repository;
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
        order.SetInitialStatus();

        await _repository.AddAsync(order);

        return order;
    }

    public async Task<Order?> GetOrderByIdAsync(Guid orderId)
    {
        return await _repository.GetByIdAsync(orderId);
    }

    public async Task<List<Order>> GetAllOrdersAsync(OrderStatus? statusFilter = null)
    {
        return await _repository.GetAllAsync(statusFilter);
    }

    public async Task<Order> UpdateOrderStatusAsync(Guid orderId, OrderStatus newStatus)
    {
        var order = await _repository.GetByIdAsync(orderId)
            ?? throw new KeyNotFoundException($"Order with ID '{orderId}' not found.");

        order.TransitionTo(newStatus);
        await _repository.SaveChangesAsync();

        return order;
    }

    public async Task<Order> CancelOrderAsync(Guid orderId)
    {
        var order = await _repository.GetByIdAsync(orderId)
            ?? throw new KeyNotFoundException($"Order with ID '{orderId}' not found.");

        order.Cancel();
        await _repository.SaveChangesAsync();

        return order;
    }

    public async Task ProcessPendingOrdersAsync()
    {
        var pendingOrders = await _repository.GetByStatusAsync(OrderStatus.PENDING);

        foreach (var order in pendingOrders)
        {
            order.TransitionTo(OrderStatus.PROCESSING);
        }

        await _repository.SaveChangesAsync();
    }
}
