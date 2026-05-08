using MediatR;
using UserService.Application.DTOs;

namespace UserService.Application.Features.Auth.Register;

public record RegisterCommand(string Email, string Password, string FirstName, string LastName)
    : IRequest<AuthResponse>;
