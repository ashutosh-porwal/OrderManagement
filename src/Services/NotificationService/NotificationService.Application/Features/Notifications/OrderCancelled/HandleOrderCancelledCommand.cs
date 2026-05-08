using MediatR;

namespace NotificationService.Application.Features.Notifications.OrderCancelled;

public record HandleOrderCancelledCommand(
    Guid OrderId,
    Guid UserId,
    DateTime CancelledAt) : IRequest;
