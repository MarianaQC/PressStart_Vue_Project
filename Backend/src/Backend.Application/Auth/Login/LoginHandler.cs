using Backend.Application.Users;

namespace Backend.Application.Auth.Login;

public class LoginHandler
{
    private readonly IUserRepository _users;

    public LoginHandler(IUserRepository users) => _users = users;

    public async Task<(bool ok, string? error, object? data)> Handle(LoginRequest req, CancellationToken ct)
    {
        var name = req.Name.Trim();
        var email = req.Email.Trim().ToLowerInvariant();

        if (name.Length < 2) return (false, "INVALID_NAME", null);
        if (!email.Contains('@')) return (false, "INVALID_EMAIL", null);

        var user = await _users.FindByNameAndEmailAsync(name, email, ct);
        if (user is null) return (false, "INVALID_CREDENTIALS", null);

        var dto = new LoginResponse(user.Id, user.Name, user.Email, user.CreatedAt);
        return (true, null, new { user = dto });
    }
}