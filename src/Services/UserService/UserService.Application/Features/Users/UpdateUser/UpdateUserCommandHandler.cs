using MediatR;
using UserService.Application.DTOs;
using UserService.Domain.Exceptions;
using UserService.Domain.Interfaces;
using Shared.Contracts.Common;

namespace UserService.Application.Features.Users.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserResponse>
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _uow;

    public UpdateUserCommandHandler(IUserRepository users, IUnitOfWork uow)
    {
        _users = users;
        _uow = uow;
    }

    public async Task<UserResponse> Handle(UpdateUserCommand cmd, CancellationToken ct)
    {
        var user = await _users.GetByIdAsync(cmd.UserId, ct)
            ?? throw new UserNotFoundException(cmd.UserId);

        user.Update(cmd.FirstName, cmd.LastName);
        await _uow.SaveChangesAsync(ct);

        return new UserResponse(user.Id, user.Email, user.FirstName, user.LastName, user.Role, user.CreatedAt);
    }
}
