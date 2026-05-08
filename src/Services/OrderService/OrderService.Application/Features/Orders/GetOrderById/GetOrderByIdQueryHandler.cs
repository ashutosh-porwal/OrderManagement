using MediatR;
using OrderService.Application.DTOs;
using OrderService.Domain.Exceptions;
using OrderService.Domain.Interfaces;

namespace OrderService.Application.Features.Orders.GetOrderById;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderResponse>
{
    private readonly IOrderRepository _orders;

    public GetOrderByIdQueryHandler(IOrderRepository orders) => _orders = orders;

    public async Task<OrderResponse> Handle(GetOrderByIdQuery query, CancellationToken ct)
    {
        var order = await _orders.GetWithItemsAsync(query.OrderId, ct)
            ?? throw new OrderNotFoundException(query.OrderId);

        return new OrderResponse(
            order.Id, order.UserId, order.Status, order.TotalAmount, order.CreatedAt,
            order.Items.Select(i => new OrderItemResponse(i.Id, i.ProductId, i.ProductName, i.UnitPrice, i.Quantity, i.Subtotal)).ToList());
    }
}
