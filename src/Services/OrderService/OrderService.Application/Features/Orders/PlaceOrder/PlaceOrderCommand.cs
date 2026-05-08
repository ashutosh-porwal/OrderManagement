using MediatR;
using OrderService.Application.DTOs;

namespace OrderService.Application.Features.Orders.PlaceOrder;

public record PlaceOrderCommand(Guid UserId, List<OrderItemRequest> Items) : IRequest<OrderResponse>;
