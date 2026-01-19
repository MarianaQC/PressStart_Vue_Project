using Backend.Domain.Users;

namespace Backend.Application.Users;

public interface IUserRepository
{
    Task<User?> FindByEmailAsync(string email, CancellationToken ct);
    Task<User?> FindByNameAndEmailAsync(string name, string email, CancellationToken ct);
    Task AddAsync(User user, CancellationToken ct);
}