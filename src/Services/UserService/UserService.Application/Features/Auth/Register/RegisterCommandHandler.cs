using MediatR;
using UserService.Application.DTOs;
using UserService.Application.Interfaces;
using UserService.Domain.Entities;
using UserService.Domain.Exceptions;
using UserService.Domain.Interfaces;
using Shared.Contracts.Common;

namespace UserService.Application.Features.Auth.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponse>
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _uow;
    private readonly IJwtTokenGenerator _jwt;
    private readonly IPasswordHasher _hasher;

    public RegisterCommandHandler(IUserRepository users, IUnitOfWork uow, IJwtTokenGenerator jwt, IPasswordHasher hasher)
    {
        _users = users;
        _uow = uow;
        _jwt = jwt;
        _hasher = hasher;
    }

    public async Task<AuthResponse> Handle(RegisterCommand cmd, CancellationToken ct)
    {
        var existing = await _users.GetByEmailAsync(cmd.Email, ct);
        if (existing is not null)
            throw new DuplicateEmailException(cmd.Email);

        var hash = _hasher.Hash(cmd.Password);
        var user = User.Create(cmd.Email, hash, cmd.FirstName, cmd.LastName);

        await _users.AddAsync(user, ct);
        await _uow.SaveChangesAsync(ct);

        var token = _jwt.GenerateToken(user);
        return new AuthResponse(token, user.Id, user.Email, user.Role);
    }
}
