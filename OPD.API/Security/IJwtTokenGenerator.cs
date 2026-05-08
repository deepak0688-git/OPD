using OPD.Domain.DTOs;

namespace OPD.API.Security;

/// <summary>
/// Generates JWT access tokens for authenticated users.
/// </summary>
public interface IJwtTokenGenerator
{
    /// <summary>
    /// Generates a JWT token for the provided user.
    /// </summary>
    string GenerateToken(UsersDTO user);
}
