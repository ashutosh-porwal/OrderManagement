using MediatR;
using UserService.Application.DTOs;

namespace UserService.Application.Features.Auth.Login;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;
