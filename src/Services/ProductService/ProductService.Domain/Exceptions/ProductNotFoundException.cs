namespace ProductService.Domain.Exceptions;

public class ProductNotFoundException : DomainException
{
    public ProductNotFoundException(Guid id) : base($"Product with id '{id}' was not found.") { }
}
