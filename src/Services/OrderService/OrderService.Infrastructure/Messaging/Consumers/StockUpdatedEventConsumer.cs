using MassTransit;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Events;

namespace OrderService.Infrastructure.Messaging.Consumers;

public class StockUpdatedEventConsumer : IConsumer<StockUpdatedEvent>
{
    private readonly ILogger<StockUpdatedEventConsumer> _logger;

    public StockUpdatedEventConsumer(ILogger<StockUpdatedEventConsumer> logger) => _logger = logger;

    public Task Consume(ConsumeContext<StockUpdatedEvent> context)
    {
        _logger.LogInformation(
            "Stock update received — ProductId: {ProductId}, NewQuantity: {Quantity}, UpdatedAt: {UpdatedAt}",
            context.Message.ProductId,
            context.Message.NewQuantity,
            context.Message.UpdatedAt);

        return Task.CompletedTask;
    }
}
