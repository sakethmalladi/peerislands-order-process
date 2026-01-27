using OrderProcessing.Domain.Enums;

namespace OrderProcessing.API.DTOs;

public class UpdateOrderStatusRequest
{
    public OrderStatus Status { get; set; }
}
