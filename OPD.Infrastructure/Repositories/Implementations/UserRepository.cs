using Microsoft.EntityFrameworkCore;
using OPD.Domain.Entities;
using OPD.Infrastructure.Data;
using OPD.Infrastructure.Repositories.Interfaces;

namespace OPD.Infrastructure.Repositories.Implementations;

/// <summary>
/// User repository implementation.
/// </summary>
public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context)
        : base(context)
    {
    }

    public Task<User?> GetUserForLoginAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        return Context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                u => u.Email == email && u.Password == password,
                cancellationToken);
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.ToLowerInvariant();
        return Context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail, cancellationToken);
    }
}
