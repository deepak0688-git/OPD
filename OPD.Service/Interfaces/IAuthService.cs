using OPD.Domain.DTOs;

namespace OPD.Service.Interfaces;

/// <summary>
/// Defines authentication operations for application users.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Validates credentials and returns authenticated user details.
    /// </summary>
    Task<UsersDTO?> AuthenticateAsync(string email, string password, CancellationToken cancellationToken = default);
}
