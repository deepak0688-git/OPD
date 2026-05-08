using OPD.Domain.DTOs;

namespace OPD.API.DTOs;

/// <summary>
/// Represents login response payload with JWT token.
/// </summary>
public class AuthResponseDto
{
    /// <summary>
    /// Gets or sets access token.
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets authenticated user data.
    /// </summary>
    public UsersDTO User { get; set; } = new();
}
