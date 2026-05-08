namespace UserService.Domain.Exceptions;

public class UserNotFoundException : DomainException
{
    public UserNotFoundException(Guid id) : base($"User with id '{id}' was not found.") { }
    public UserNotFoundException(string email) : base($"User with email '{email}' was not found.") { }
}
