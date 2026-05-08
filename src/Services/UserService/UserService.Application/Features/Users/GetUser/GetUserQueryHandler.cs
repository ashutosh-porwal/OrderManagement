using MediatR;
using UserService.Application.DTOs;
using UserService.Domain.Exceptions;
using UserService.Domain.Interfaces;

namespace UserService.Application.Features.Users.GetUser;

public class GetUserQueryHandler : IRequestHandler<GetUserQuery, UserResponse>
{
    private readonly IUserRepository _users;

    public GetUserQueryHandler(IUserRepository users) => _users = users;

    public async Task<UserResponse> Handle(GetUserQuery query, CancellationToken ct)
    {
        var user = await _users.GetByIdAsync(query.UserId, ct)
            ?? throw new UserNotFoundException(query.UserId);

        return new UserResponse(user.Id, user.Email, user.FirstName, user.LastName, user.Role, user.CreatedAt);
    }
}
