namespace ProductService.Domain.Exceptions;

public class InsufficientStockException : DomainException
{
    public InsufficientStockException(Guid productId, int current, int requested)
        : base($"Product '{productId}' has insufficient stock. Current: {current}, Requested change: {requested}.") { }
}
