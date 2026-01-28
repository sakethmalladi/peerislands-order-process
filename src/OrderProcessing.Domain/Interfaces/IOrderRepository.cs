using OrderProcessing.Domain.Entities;
using OrderProcessing.Domain.Enums;

namespace OrderProcessing.Domain.Interfaces;

public interface IOrderRepository
{
    Task<Order> AddAsync(Order order);
    Task<Order?> GetByIdAsync(Guid orderId);
    Task<List<Order>> GetAllAsync(OrderStatus? statusFilter = null);
    Task<List<Order>> GetByStatusAsync(OrderStatus status);
    Task SaveChangesAsync();
}
