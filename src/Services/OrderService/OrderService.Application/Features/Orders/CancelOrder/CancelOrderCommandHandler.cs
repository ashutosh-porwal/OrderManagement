using MediatR;
using OrderService.Application.DTOs;
using OrderService.Domain.Exceptions;
using OrderService.Domain.Interfaces;
using Shared.Contracts.Common;
using Shared.Contracts.Events;

namespace OrderService.Application.Features.Orders.CancelOrder;

public class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand, OrderResponse>
{
    private readonly IOrderRepository _orders;
    private readonly IUnitOfWork _uow;
    private readonly IEventBus _eventBus;

    public CancelOrderCommandHandler(IOrderRepository orders, IUnitOfWork uow, IEventBus eventBus)
    {
        _orders = orders;
        _uow = uow;
        _eventBus = eventBus;
    }

    public async Task<OrderResponse> Handle(CancelOrderCommand cmd, CancellationToken ct)
    {
        var order = await _orders.GetWithItemsAsync(cmd.OrderId, ct)
            ?? throw new OrderNotFoundException(cmd.OrderId);

        order.Cancel();
        await _uow.SaveChangesAsync(ct);

        await _eventBus.PublishAsync(
            new OrderCancelledEvent(order.Id, order.UserId, DateTime.UtcNow), ct);

        return new OrderResponse(
            order.Id, order.UserId, order.Status, order.TotalAmount, order.CreatedAt,
            order.Items.Select(i => new OrderItemResponse(i.Id, i.ProductId, i.ProductName, i.UnitPrice, i.Quantity, i.Subtotal)).ToList());
    }
}
