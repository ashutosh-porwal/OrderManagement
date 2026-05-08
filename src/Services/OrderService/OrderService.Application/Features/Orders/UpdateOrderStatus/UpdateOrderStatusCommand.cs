using MediatR;
using OrderService.Application.DTOs;

namespace OrderService.Application.Features.Orders.UpdateOrderStatus;

public record UpdateOrderStatusCommand(Guid OrderId, string Status) : IRequest<OrderResponse>;
