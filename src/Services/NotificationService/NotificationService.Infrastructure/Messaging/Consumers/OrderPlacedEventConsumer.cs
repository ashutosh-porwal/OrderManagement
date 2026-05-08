using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using NotificationService.Application.Features.Notifications.OrderPlaced;
using Shared.Contracts.Events;

namespace NotificationService.Infrastructure.Messaging.Consumers;

public class OrderPlacedEventConsumer : IConsumer<OrderPlacedEvent>
{
    private readonly IMediator _mediator;
    private readonly ILogger<OrderPlacedEventConsumer> _logger;

    public OrderPlacedEventConsumer(IMediator mediator, ILogger<OrderPlacedEventConsumer> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderPlacedEvent> context)
    {
        var msg = context.Message;
        _logger.LogInformation("Received OrderPlacedEvent for OrderId: {OrderId}", msg.OrderId);

        await _mediator.Send(new HandleOrderPlacedCommand(msg.OrderId, msg.UserId, msg.TotalAmount, msg.PlacedAt),
            context.CancellationToken);
    }
}
