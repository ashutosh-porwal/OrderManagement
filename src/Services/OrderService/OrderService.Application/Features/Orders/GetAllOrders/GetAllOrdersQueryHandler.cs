using MediatR;
using OrderService.Application.DTOs;
using OrderService.Domain.Interfaces;

namespace OrderService.Application.Features.Orders.GetAllOrders;

public class GetAllOrdersQueryHandler : IRequestHandler<GetAllOrdersQuery, List<OrderResponse>>
{
    private readonly IOrderRepository _orders;

    public GetAllOrdersQueryHandler(IOrderRepository orders) => _orders = orders;

    public async Task<List<OrderResponse>> Handle(GetAllOrdersQuery query, CancellationToken ct)
    {
        var orders = await _orders.GetAllWithItemsAsync(ct);

        return orders.Select(order => new OrderResponse(
            order.Id, order.UserId, order.Status, order.TotalAmount, order.CreatedAt,
            order.Items.Select(i => new OrderItemResponse(
                i.Id, i.ProductId, i.ProductName, i.UnitPrice, i.Quantity, i.Subtotal
            )).ToList()
        )).ToList();
    }
}
