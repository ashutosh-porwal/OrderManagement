namespace Shared.Contracts.Events;

public record StockUpdatedEvent(
    Guid ProductId,
    int NewQuantity,
    DateTime UpdatedAt);
