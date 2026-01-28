using Microsoft.AspNetCore.Mvc;
using OrderProcessing.API.DTOs;
using OrderProcessing.Domain.Interfaces;
using OrderProcessing.Domain.Entities;
using OrderProcessing.Domain.Enums;

namespace OrderProcessing.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        var items = request.Items.Select(i => new OrderItem
        {
            ProductId = i.ProductId,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice
        }).ToList();

        var order = await _orderService.CreateOrderAsync(request.CustomerId, items);
        var response = OrderResponse.FromEntity(order);
        return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, response);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOrderById(Guid id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);
        if (order == null)
            return NotFound();

        return Ok(OrderResponse.FromEntity(order));
    }

    [HttpGet]
    public async Task<IActionResult> GetAllOrders([FromQuery] OrderStatus? status = null)
    {
        var orders = await _orderService.GetAllOrdersAsync(status);
        return Ok(orders.Select(OrderResponse.FromEntity));
    }

    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> UpdateOrderStatus(Guid id, [FromBody] UpdateOrderStatusRequest request)
    {
        var order = await _orderService.UpdateOrderStatusAsync(id, request.Status);
        return Ok(OrderResponse.FromEntity(order));
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> CancelOrder(Guid id)
    {
        var order = await _orderService.CancelOrderAsync(id);
        return Ok(OrderResponse.FromEntity(order));
    }
}
