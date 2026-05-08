namespace OrderService.Domain.Exceptions;

public class InvalidOrderStatusException : DomainException
{
    public InvalidOrderStatusException(string status)
        : base($"'{status}' is not a valid order status.") { }
}
