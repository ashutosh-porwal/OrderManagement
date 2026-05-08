namespace OrderService.Domain.Exceptions;

public class OrderCannotBeCancelledException : DomainException
{
    public OrderCannotBeCancelledException(Guid orderId, string currentStatus)
        : base($"Order '{orderId}' cannot be cancelled because it is in '{currentStatus}' status.") { }
}
