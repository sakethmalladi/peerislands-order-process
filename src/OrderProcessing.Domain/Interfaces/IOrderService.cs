using OrderProcessing.Domain.Entities;
using OrderProcessing.Domain.Enums;

namespace OrderProcessing.Domain.Interfaces;

public interface IOrderService
{
    Task<Order> CreateOrderAsync(string customerId, List<OrderItem> items);
    Task<Order?> GetOrderByIdAsync(Guid orderId);
    Task<List<Order>> GetAllOrdersAsync(OrderStatus? statusFilter = null);
    Task<Order> UpdateOrderStatusAsync(Guid orderId, OrderStatus newStatus);
    Task<Order> CancelOrderAsync(Guid orderId);
    Task ProcessPendingOrdersAsync();
}
