namespace Shared.Contracts.Events;

public record OrderCancelledEvent(
    Guid OrderId,
    Guid UserId,
    DateTime CancelledAt);
