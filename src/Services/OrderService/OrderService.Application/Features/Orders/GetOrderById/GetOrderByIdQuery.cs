using MediatR;
using OrderService.Application.DTOs;

namespace OrderService.Application.Features.Orders.GetOrderById;

public record GetOrderByIdQuery(Guid OrderId) : IRequest<OrderResponse>;
