using MediatR;
using OrderService.Application.DTOs;

namespace OrderService.Application.Features.Orders.GetOrdersByUser;

public record GetOrdersByUserQuery(Guid UserId) : IRequest<List<OrderResponse>>;
