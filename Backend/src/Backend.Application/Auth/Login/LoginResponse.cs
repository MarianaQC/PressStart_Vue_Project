namespace Backend.Application.Auth.Login;

public record LoginResponse(Guid Id, string Name, string Email, DateTime CreatedAt);