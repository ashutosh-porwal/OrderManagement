using MediatR;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Interfaces;
using Shared.Contracts.Common;

namespace NotificationService.Application.Features.Notifications.OrderCancelled;

public class HandleOrderCancelledCommandHandler : IRequestHandler<HandleOrderCancelledCommand>
{
    private readonly INotificationLogRepository _repo;
    private readonly IUnitOfWork _uow;

    public HandleOrderCancelledCommandHandler(INotificationLogRepository repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task Handle(HandleOrderCancelledCommand cmd, CancellationToken ct)
    {
        var message = $"Your order {cmd.OrderId} has been cancelled on {cmd.CancelledAt:u}.";
        var log = NotificationLog.Create(cmd.OrderId, cmd.UserId, "OrderCancelled", message);

        await _repo.AddAsync(log, ct);
        await _uow.SaveChangesAsync(ct);
    }
}
