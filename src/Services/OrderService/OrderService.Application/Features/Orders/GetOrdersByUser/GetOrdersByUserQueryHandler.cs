using MediatR;
using OrderService.Application.DTOs;
using OrderService.Domain.Interfaces;

namespace OrderService.Application.Features.Orders.GetOrdersByUser;

public class GetOrdersByUserQueryHandler : IRequestHandler<GetOrdersByUserQuery, List<OrderResponse>>
{
    private readonly IOrderRepository _orders;

    public GetOrdersByUserQueryHandler(IOrderRepository orders) => _orders = orders;

    public async Task<List<OrderResponse>> Handle(GetOrdersByUserQuery query, CancellationToken ct)
    {
        var orders = await _orders.GetByUserIdAsync(query.UserId, ct);

        return orders.Select(order => new OrderResponse(
            order.Id, order.UserId, order.Status, order.TotalAmount, order.CreatedAt,
            order.Items.Select(i => new OrderItemResponse(i.Id, i.ProductId, i.ProductName, i.UnitPrice, i.Quantity, i.Subtotal)).ToList()
        )).ToList();
    }
}
