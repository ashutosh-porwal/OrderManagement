namespace Shared.Contracts.Events;

public record OrderStatusChangedEvent(
    Guid OrderId,
    Guid UserId,
    string OldStatus,
    string NewStatus,
    DateTime ChangedAt);
