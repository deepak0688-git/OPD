namespace OPD.UI.Models;

/// <summary>
/// Represents login request payload sent to API.
/// </summary>
public class AuthLoginRequest
{
    /// <summary>
    /// Gets or sets user email.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets user password.
    /// </summary>
    public string Password { get; set; } = string.Empty;
}
