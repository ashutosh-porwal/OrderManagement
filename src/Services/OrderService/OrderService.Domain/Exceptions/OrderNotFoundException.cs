namespace OrderService.Domain.Exceptions;

public class OrderNotFoundException : DomainException
{
    public OrderNotFoundException(Guid id) : base($"Order with id '{id}' was not found.") { }
}
