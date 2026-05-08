using MediatR;

namespace NotificationService.Application.Features.Notifications.OrderPlaced;

public record HandleOrderPlacedCommand(
    Guid OrderId,
    Guid UserId,
    decimal TotalAmount,
    DateTime PlacedAt) : IRequest;
