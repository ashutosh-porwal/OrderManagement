namespace UserService.Application.DTOs;

public record RegisterRequest(string Email, string Password, string FirstName, string LastName);

public record LoginRequest(string Email, string Password);

public record AuthResponse(string Token, Guid UserId, string Email, string Role);

public record UserResponse(Guid Id, string Email, string FirstName, string LastName, string Role, DateTime CreatedAt);

public record UpdateUserRequest(string FirstName, string LastName);
