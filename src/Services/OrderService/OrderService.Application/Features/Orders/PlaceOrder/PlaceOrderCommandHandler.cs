using MediatR;
using OrderService.Application.DTOs;
using OrderService.Application.Interfaces;
using OrderService.Domain.Entities;
using OrderService.Domain.Exceptions;
using OrderService.Domain.Interfaces;
using Shared.Contracts.Common;
using Shared.Contracts.Events;

namespace OrderService.Application.Features.Orders.PlaceOrder;

public class PlaceOrderCommandHandler : IRequestHandler<PlaceOrderCommand, OrderResponse>
{
    private readonly IOrderRepository _orders;
    private readonly IUnitOfWork _uow;
    private readonly IProductServiceClient _productClient;
    private readonly IEventBus _eventBus;

    public PlaceOrderCommandHandler(
        IOrderRepository orders,
        IUnitOfWork uow,
        IProductServiceClient productClient,
        IEventBus eventBus)
    {
        _orders = orders;
        _uow = uow;
        _productClient = productClient;
        _eventBus = eventBus;
    }

    public async Task<OrderResponse> Handle(PlaceOrderCommand cmd, CancellationToken ct)
    {
        var orderItems = new List<OrderItem>();

        foreach (var itemReq in cmd.Items)
        {
            var product = await _productClient.GetProductAsync(itemReq.ProductId, ct);

            if (product.StockQuantity < itemReq.Quantity)
                throw new InsufficientStockException(product.Id, product.StockQuantity, itemReq.Quantity);

            orderItems.Add(OrderItem.Create(product.Id, product.Name, product.Price, itemReq.Quantity));
        }

        var order = Order.Create(cmd.UserId, orderItems);

        await _orders.AddAsync(order, ct);
        await _uow.SaveChangesAsync(ct);

        await _eventBus.PublishAsync(
            new OrderPlacedEvent(order.Id, order.UserId, order.TotalAmount, order.CreatedAt), ct);

        return MapToResponse(order);
    }

    private static OrderResponse MapToResponse(Order order) =>
        new(order.Id, order.UserId, order.Status, order.TotalAmount, order.CreatedAt,
            order.Items.Select(i => new OrderItemResponse(i.Id, i.ProductId, i.ProductName, i.UnitPrice, i.Quantity, i.Subtotal)).ToList());
}
