using System.ComponentModel.DataAnnotations;

namespace OPD.API.DTOs;

/// <summary>
/// Represents login request payload.
/// </summary>
public class AuthLoginRequestDto
{
    /// <summary>
    /// Gets or sets login email.
    /// </summary>
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets login password.
    /// </summary>
    [Required]
    public string Password { get; set; } = string.Empty;
}
