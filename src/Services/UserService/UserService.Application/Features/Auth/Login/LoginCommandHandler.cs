using MediatR;
using UserService.Application.DTOs;
using UserService.Application.Interfaces;
using UserService.Domain.Exceptions;
using UserService.Domain.Interfaces;

namespace UserService.Application.Features.Auth.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse>
{
    private readonly IUserRepository _users;
    private readonly IJwtTokenGenerator _jwt;
    private readonly IPasswordHasher _hasher;

    public LoginCommandHandler(IUserRepository users, IJwtTokenGenerator jwt, IPasswordHasher hasher)
    {
        _users = users;
        _jwt = jwt;
        _hasher = hasher;
    }

    public async Task<AuthResponse> Handle(LoginCommand cmd, CancellationToken ct)
    {
        var user = await _users.GetByEmailAsync(cmd.Email, ct)
            ?? throw new InvalidCredentialsException();

        if (!_hasher.Verify(cmd.Password, user.PasswordHash))
            throw new InvalidCredentialsException();

        var token = _jwt.GenerateToken(user);
        return new AuthResponse(token, user.Id, user.Email, user.Role);
    }
}
