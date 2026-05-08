using MediatR;
using OrderService.Application.DTOs;

namespace OrderService.Application.Features.Orders.CancelOrder;

public record CancelOrderCommand(Guid OrderId) : IRequest<OrderResponse>;
