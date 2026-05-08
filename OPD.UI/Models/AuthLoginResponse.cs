namespace OPD.UI.Models;

/// <summary>
/// Represents login response payload from API.
/// </summary>
public class AuthLoginResponse
{
    /// <summary>
    /// Gets or sets JWT token.
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets authenticated user details.
    /// </summary>
    public AuthenticatedUser User { get; set; } = new();
}
