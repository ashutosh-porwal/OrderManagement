using Microsoft.EntityFrameworkCore;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Interfaces;

namespace NotificationService.Infrastructure.Persistence.Repositories;

public class NotificationLogRepository : INotificationLogRepository
{
    private readonly NotificationDbContext _db;

    public NotificationLogRepository(NotificationDbContext db) => _db = db;

    public async Task<NotificationLog?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.NotificationLogs.FindAsync([id], ct);

    public async Task<IEnumerable<NotificationLog>> GetAllAsync(CancellationToken ct = default) =>
        await _db.NotificationLogs.ToListAsync(ct);

    public async Task AddAsync(NotificationLog entity, CancellationToken ct = default) =>
        await _db.NotificationLogs.AddAsync(entity, ct);

    public void Update(NotificationLog entity) => _db.NotificationLogs.Update(entity);

    public void Delete(NotificationLog entity) => _db.NotificationLogs.Remove(entity);

    public async Task<IEnumerable<NotificationLog>> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default) =>
        await _db.NotificationLogs.Where(x => x.OrderId == orderId).ToListAsync(ct);
}
