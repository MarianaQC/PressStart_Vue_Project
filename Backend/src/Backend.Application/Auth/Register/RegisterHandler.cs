using Backend.Application.Users;
using Backend.Domain.Users;

namespace Backend.Application.Auth.Register;

public class RegisterHandler
{
    private readonly IUserRepository _users;

    public RegisterHandler(IUserRepository users) => _users = users;

    public async Task<(bool ok, string? error, object? data)> Handle(RegisterRequest req, CancellationToken ct)
    {
        var name = req.Name.Trim();
        var email = req.Email.Trim().ToLowerInvariant();

        if (name.Length < 2) return (false, "INVALID_NAME", null);
        if (!email.Contains('@')) return (false, "INVALID_EMAIL", null);

        var exists = await _users.FindByEmailAsync(email, ct);
        if (exists is not null) return (false, "EMAIL_ALREADY_EXISTS", null);

        var user = new User(name, email);
        await _users.AddAsync(user, ct);

        return (true, null, new
        {
            user = new { user.Id, user.Name, user.Email, user.CreatedAt }
        });
    }
}