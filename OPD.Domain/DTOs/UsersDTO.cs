using System.ComponentModel.DataAnnotations;
using OPD.Domain.Constants;

namespace OPD.Domain.DTOs;

/// <summary>
/// Represents system user details shared across layers.
/// </summary>
public class UsersDTO
{
    /// <summary>
    /// Gets or sets the unique user identifier.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "UserId must be greater than 0.")]
    public int UserId { get; set; }

    /// <summary>
    /// Gets or sets the user's first name.
    /// </summary>
    [Required(ErrorMessage = "FirstName is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "FirstName must be between 2 and 50 characters.")]
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user's last name.
    /// </summary>
    [Required(ErrorMessage = "LastName is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "LastName must be between 2 and 50 characters.")]
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user's email address.
    /// </summary>
    [Required(ErrorMessage = "Email is required.")]
    [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
    [EmailAddress(ErrorMessage = "Email format is invalid.")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user's password.
    /// </summary>
    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 100 characters.")]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the type of user.
    /// </summary>
    [Required(ErrorMessage = "UserType is required.")]
    [StringLength(30, MinimumLength = 3, ErrorMessage = "UserType must be between 3 and 30 characters.")]
    [RegularExpression(UserTypes.AllowedPattern, ErrorMessage = "UserType must be one of: Admin, Doctor, Staff, Receptionist.")]
    public string UserType { get; set; } = string.Empty;
}
