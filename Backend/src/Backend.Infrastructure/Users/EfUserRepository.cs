using Backend.Application.Users;
using Backend.Domain.Users;
using Backend.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;



namespace Backend.Infrastructure.Users;

public class EfUserRepository : IUserRepository
{
    private readonly AppDbContext _db;
    public EfUserRepository(AppDbContext db) => _db = db;

    public Task<User?> FindByNameAndEmailAsync(string name, string email, CancellationToken ct) =>
        _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Name == name && x.Email == email, ct);

    public async Task AddAsync(User user, CancellationToken ct)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);
    }
    
    public Task<User?> FindByEmailAsync(string email, CancellationToken ct) =>
        _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Email == email, ct);
    
    


}