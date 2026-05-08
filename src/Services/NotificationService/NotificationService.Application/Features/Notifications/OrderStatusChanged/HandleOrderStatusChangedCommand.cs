using MediatR;

namespace NotificationService.Application.Features.Notifications.OrderStatusChanged;

public record HandleOrderStatusChangedCommand(
    Guid OrderId,
    Guid UserId,
    string OldStatus,
    string NewStatus,
    DateTime ChangedAt) : IRequest;
