using MediatR;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Interfaces;
using Shared.Contracts.Common;

namespace NotificationService.Application.Features.Notifications.OrderPlaced;

public class HandleOrderPlacedCommandHandler : IRequestHandler<HandleOrderPlacedCommand>
{
    private readonly INotificationLogRepository _repo;
    private readonly IUnitOfWork _uow;

    public HandleOrderPlacedCommandHandler(INotificationLogRepository repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task Handle(HandleOrderPlacedCommand cmd, CancellationToken ct)
    {
        var message = $"Your order {cmd.OrderId} has been placed successfully. Total: {cmd.TotalAmount:C}";
        var log = NotificationLog.Create(cmd.OrderId, cmd.UserId, "OrderPlaced", message);

        await _repo.AddAsync(log, ct);
        await _uow.SaveChangesAsync(ct);
    }
}
