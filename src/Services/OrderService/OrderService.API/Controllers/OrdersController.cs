using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Application.DTOs;
using OrderService.Application.Features.Orders.CancelOrder;
using OrderService.Application.Features.Orders.GetAllOrders;
using OrderService.Application.Features.Orders.GetOrderById;
using OrderService.Application.Features.Orders.GetOrdersByUser;
using OrderService.Application.Features.Orders.PlaceOrder;
using OrderService.Application.Features.Orders.UpdateOrderStatus;

namespace OrderService.API.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator) => _mediator = mediator;

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllOrdersQuery(), ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderRequest req, CancellationToken ct)
    {
        var userId = GetCallerId();
        var result = await _mediator.Send(new PlaceOrderCommand(userId, req.Items), ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetOrderByIdQuery(id), ct);
        if (!IsOwnerOrAdmin(result.UserId)) return Forbid();
        return Ok(result);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetByUser(Guid userId, CancellationToken ct)
    {
        if (!IsOwnerOrAdmin(userId)) return Forbid();
        var result = await _mediator.Send(new GetOrdersByUserQuery(userId), ct);
        return Ok(result);
    }

    [HttpPatch("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
    {
        var order = await _mediator.Send(new GetOrderByIdQuery(id), ct);
        if (!IsOwnerOrAdmin(order.UserId)) return Forbid();

        var result = await _mediator.Send(new CancelOrderCommand(id), ct);
        return Ok(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateOrderStatusRequest req, CancellationToken ct)
    {
        var result = await _mediator.Send(new UpdateOrderStatusCommand(id, req.Status), ct);
        return Ok(result);
    }

    private Guid GetCallerId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(raw, out var id) ? id : Guid.Empty;
    }

    private bool IsOwnerOrAdmin(Guid ownerId)
        => User.IsInRole("Admin") || GetCallerId() == ownerId;
}
