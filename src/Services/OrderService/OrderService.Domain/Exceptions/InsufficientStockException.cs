namespace OrderService.Domain.Exceptions;

public class InsufficientStockException : DomainException
{
    public InsufficientStockException(Guid productId, int available, int requested)
        : base($"Product '{productId}' has insufficient stock. Available: {available}, Requested: {requested}.") { }
}
