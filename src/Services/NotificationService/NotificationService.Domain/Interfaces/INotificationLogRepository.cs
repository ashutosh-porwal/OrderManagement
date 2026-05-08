using NotificationService.Domain.Entities;
using Shared.Contracts.Common;

namespace NotificationService.Domain.Interfaces;

public interface INotificationLogRepository : IRepository<NotificationLog>
{
    Task<IEnumerable<NotificationLog>> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default);
}
