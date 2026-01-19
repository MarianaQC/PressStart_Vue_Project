
namespace Backend.Domain.Users;



public class User
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    private User() { } // Para EF Core

    public User(string name, string email)
    {
        Name = name.Trim();
        Email = email.Trim().ToLowerInvariant();

        if (Name.Length < 2)
            throw new ArgumentException("Invalid name");

        if (!Email.Contains('@'))
            throw new ArgumentException("Invalid email");
    }
}