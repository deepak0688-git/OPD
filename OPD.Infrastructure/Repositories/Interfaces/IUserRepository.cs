using OPD.Domain.Entities;

namespace OPD.Infrastructure.Repositories.Interfaces;

/// <summary>
/// Defines user-specific repository operations.
/// </summary>
public interface IUserRepository : IGenericRepository<User>
{
    /// <summary>
    /// Fetches user details for login.
    /// </summary>
    Task<User?> GetUserForLoginAsync(string email, string password, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetches user details by email.
    /// </summary>
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}
