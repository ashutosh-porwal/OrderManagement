using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using NotificationService.Application.Features.Notifications.OrderStatusChanged;
using Shared.Contracts.Events;

namespace NotificationService.Infrastructure.Messaging.Consumers;

public class OrderStatusChangedEventConsumer : IConsumer<OrderStatusChangedEvent>
{
    private readonly IMediator _mediator;
    private readonly ILogger<OrderStatusChangedEventConsumer> _logger;

    public OrderStatusChangedEventConsumer(IMediator mediator, ILogger<OrderStatusChangedEventConsumer> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderStatusChangedEvent> context)
    {
        var msg = context.Message;
        _logger.LogInformation("Received OrderStatusChangedEvent for OrderId: {OrderId}, {Old} → {New}",
            msg.OrderId, msg.OldStatus, msg.NewStatus);

        await _mediator.Send(new HandleOrderStatusChangedCommand(
            msg.OrderId, msg.UserId, msg.OldStatus, msg.NewStatus, msg.ChangedAt),
            context.CancellationToken);
    }
}
