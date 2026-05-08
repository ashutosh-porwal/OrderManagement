using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using NotificationService.Application.Features.Notifications.OrderCancelled;
using Shared.Contracts.Events;

namespace NotificationService.Infrastructure.Messaging.Consumers;

public class OrderCancelledEventConsumer : IConsumer<OrderCancelledEvent>
{
    private readonly IMediator _mediator;
    private readonly ILogger<OrderCancelledEventConsumer> _logger;

    public OrderCancelledEventConsumer(IMediator mediator, ILogger<OrderCancelledEventConsumer> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderCancelledEvent> context)
    {
        var msg = context.Message;
        _logger.LogInformation("Received OrderCancelledEvent for OrderId: {OrderId}", msg.OrderId);

        await _mediator.Send(new HandleOrderCancelledCommand(msg.OrderId, msg.UserId, msg.CancelledAt),
            context.CancellationToken);
    }
}
