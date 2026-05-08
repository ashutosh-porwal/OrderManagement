namespace NotificationService.Domain.Entities;

public class NotificationLog
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid UserId { get; private set; }
    public string EventType { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public DateTime SentAt { get; private set; }

    private NotificationLog() { }

    public static NotificationLog Create(Guid orderId, Guid userId, string eventType, string message)
    {
        return new NotificationLog
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            UserId = userId,
            EventType = eventType,
            Message = message,
            SentAt = DateTime.UtcNow
        };
    }
}
