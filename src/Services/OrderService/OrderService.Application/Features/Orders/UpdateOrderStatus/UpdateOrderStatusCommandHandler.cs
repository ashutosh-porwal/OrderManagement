using MediatR;
using OrderService.Application.DTOs;
using OrderService.Domain.Exceptions;
using OrderService.Domain.Interfaces;
using Shared.Contracts.Common;
using Shared.Contracts.Events;

namespace OrderService.Application.Features.Orders.UpdateOrderStatus;

public class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand, OrderResponse>
{
    private readonly IOrderRepository _orders;
    private readonly IUnitOfWork _uow;
    private readonly IEventBus _eventBus;

    public UpdateOrderStatusCommandHandler(IOrderRepository orders, IUnitOfWork uow, IEventBus eventBus)
    {
        _orders = orders;
        _uow = uow;
        _eventBus = eventBus;
    }

    public async Task<OrderResponse> Handle(UpdateOrderStatusCommand cmd, CancellationToken ct)
    {
        var order = await _orders.GetWithItemsAsync(cmd.OrderId, ct)
            ?? throw new OrderNotFoundException(cmd.OrderId);

        var oldStatus = order.Status;
        order.UpdateStatus(cmd.Status);
        await _uow.SaveChangesAsync(ct);

        await _eventBus.PublishAsync(
            new OrderStatusChangedEvent(order.Id, order.UserId, oldStatus, order.Status, DateTime.UtcNow), ct);

        return new OrderResponse(
            order.Id, order.UserId, order.Status, order.TotalAmount, order.CreatedAt,
            order.Items.Select(i => new OrderItemResponse(i.Id, i.ProductId, i.ProductName, i.UnitPrice, i.Quantity, i.Subtotal)).ToList());
    }
}
