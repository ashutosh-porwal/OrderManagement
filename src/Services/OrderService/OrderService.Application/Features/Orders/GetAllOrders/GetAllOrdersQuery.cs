using MediatR;
using OrderService.Application.DTOs;

namespace OrderService.Application.Features.Orders.GetAllOrders;

public record GetAllOrdersQuery : IRequest<List<OrderResponse>>;
