using System.ComponentModel.DataAnnotations;

namespace OPD.Domain.DTOs;

/// <summary>
/// Represents doctor details shared across layers.
/// </summary>
public class DoctorDTO
{
    /// <summary>
    /// Gets or sets the unique doctor identifier.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "DoctorId must be greater than 0.")]
    public int DoctorId { get; set; }

    /// <summary>
    /// Gets or sets the doctor's full name.
    /// </summary>
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the doctor's email address.
    /// </summary>
    [Required(ErrorMessage = "Email is required.")]
    [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
    [EmailAddress(ErrorMessage = "Email format is invalid.")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the doctor's mobile number.
    /// </summary>
    [Required(ErrorMessage = "Mobile is required.")]
    [StringLength(15, MinimumLength = 10, ErrorMessage = "Mobile must be between 10 and 15 characters.")]
    [RegularExpression(@"^[0-9]{10,15}$", ErrorMessage = "Mobile must contain only digits and be 10 to 15 digits long.")]
    public string Mobile { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the doctor's specialty.
    /// </summary>
    [Required(ErrorMessage = "Specialty is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Specialty must be between 2 and 100 characters.")]
    public string Specialty { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the linked user account identifier for this doctor.
    /// </summary>
    public int? UserId { get; set; }
}
