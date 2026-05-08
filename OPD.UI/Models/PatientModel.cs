using System.ComponentModel.DataAnnotations;

namespace OPD.UI.Models;

/// <summary>
/// Represents patient data used by the UI registration screen.
/// </summary>
public sealed class PatientModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Patient Id must be greater than 0.")]
    public int PatientId { get; set; }

    [Required(ErrorMessage = "Patient name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Patient name must be between 2 and 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mobile is required.")]
    [StringLength(15, MinimumLength = 10, ErrorMessage = "Mobile must be between 10 and 15 digits.")]
    [RegularExpression(@"^[0-9]{10,15}$", ErrorMessage = "Mobile must contain only digits and be 10 to 15 digits long.")]
    public string Mobile { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
    [EmailAddress(ErrorMessage = "Email format is invalid.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100 characters.")]
    public string City { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the doctor identifier assigned to the patient.
    /// </summary>
    public int DoctorId { get; set; }
}
