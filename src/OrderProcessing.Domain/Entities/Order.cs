using OrderProcessing.Domain.Enums;

namespace OrderProcessing.Domain.Entities;

public class Order
{
    private static readonly Dictionary<OrderStatus, HashSet<OrderStatus>> ValidTransitions = new()
    {
        { OrderStatus.PENDING, new HashSet<OrderStatus> { OrderStatus.PROCESSING, OrderStatus.CANCELLED } },
        { OrderStatus.PROCESSING, new HashSet<OrderStatus> { OrderStatus.SHIPPED } },
        { OrderStatus.SHIPPED, new HashSet<OrderStatus> { OrderStatus.DELIVERED } },
        { OrderStatus.DELIVERED, new HashSet<OrderStatus>() },
        { OrderStatus.CANCELLED, new HashSet<OrderStatus>() }
    };

    public Guid Id { get; set; }
    public string CustomerId { get; set; } = string.Empty;
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<OrderItem> Items { get; set; } = new();

    public bool CanTransitionTo(OrderStatus newStatus)
    {
        return ValidTransitions.TryGetValue(Status, out var allowed) && allowed.Contains(newStatus);
    }

    public void TransitionTo(OrderStatus newStatus)
    {
        if (!CanTransitionTo(newStatus))
            throw new InvalidOperationException($"Cannot transition from '{Status}' to '{newStatus}'.");

        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status != OrderStatus.PENDING)
            throw new InvalidOperationException($"Cannot cancel order. Only PENDING orders can be cancelled. Current status: '{Status}'.");

        Status = OrderStatus.CANCELLED;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetInitialStatus()
    {
        Status = OrderStatus.PENDING;
    }

    /// <summary>
    /// Sets the status directly. For testing purposes only.
    /// </summary>
    internal void SetStatusForTesting(OrderStatus status)
    {
        Status = status;
        UpdatedAt = DateTime.UtcNow;
    }
}
