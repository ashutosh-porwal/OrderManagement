using MediatR;
using UserService.Application.DTOs;

namespace UserService.Application.Features.Users.GetUser;

public record GetUserQuery(Guid UserId) : IRequest<UserResponse>;
