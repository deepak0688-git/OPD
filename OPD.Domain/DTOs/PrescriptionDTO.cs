using System.ComponentModel.DataAnnotations;

namespace OPD.Domain.DTOs;

/// <summary>
/// Represents prescription header details shared across layers.
/// </summary>
public class PrescriptionDTO
{
    /// <summary>
    /// Gets or sets the unique prescription identifier.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "PrescId must be greater than 0.")]
    public int PrescId { get; set; }

    /// <summary>
    /// Gets or sets the related patient identifier.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "PatientId must be greater than 0.")]
    public int PatientId { get; set; }

    /// <summary>
    /// Gets or sets the related doctor identifier.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "DoctorId must be greater than 0.")]
    public int DoctorId { get; set; }

    /// <summary>
    /// Gets or sets the diagnosis summary.
    /// </summary>
    [Required(ErrorMessage = "Diagnosis is required.")]
    [StringLength(500, MinimumLength = 3, ErrorMessage = "Diagnosis must be between 3 and 500 characters.")]
    public string Diagnosis { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the treatment details.
    /// </summary>
    [Required(ErrorMessage = "Treatment is required.")]
    [StringLength(1000, MinimumLength = 3, ErrorMessage = "Treatment must be between 3 and 1000 characters.")]
    public string Treatment { get; set; } = string.Empty;
}
