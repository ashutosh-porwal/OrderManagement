using MediatR;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Interfaces;
using Shared.Contracts.Common;

namespace NotificationService.Application.Features.Notifications.OrderStatusChanged;

public class HandleOrderStatusChangedCommandHandler : IRequestHandler<HandleOrderStatusChangedCommand>
{
    private readonly INotificationLogRepository _repo;
    private readonly IUnitOfWork _uow;

    public HandleOrderStatusChangedCommandHandler(INotificationLogRepository repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task Handle(HandleOrderStatusChangedCommand cmd, CancellationToken ct)
    {
        var message = $"Order {cmd.OrderId} status changed from {cmd.OldStatus} to {cmd.NewStatus} at {cmd.ChangedAt:u}.";
        var log = NotificationLog.Create(cmd.OrderId, cmd.UserId, "OrderStatusChanged", message);

        await _repo.AddAsync(log, ct);
        await _uow.SaveChangesAsync(ct);
    }
}
