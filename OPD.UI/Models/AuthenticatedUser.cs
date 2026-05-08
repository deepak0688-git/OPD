namespace OPD.UI.Models;

/// <summary>
/// Represents authenticated user details returned by API.
/// </summary>
public class AuthenticatedUser
{
    /// <summary>
    /// Gets or sets user identifier.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Gets or sets first name.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets last name.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets user type.
    /// </summary>
    public string UserType { get; set; } = string.Empty;
}
