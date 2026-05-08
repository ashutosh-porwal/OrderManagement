using MediatR;
using UserService.Application.DTOs;

namespace UserService.Application.Features.Users.UpdateUser;

public record UpdateUserCommand(Guid UserId, string FirstName, string LastName) : IRequest<UserResponse>;
