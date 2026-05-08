using System.ComponentModel.DataAnnotations;

namespace OPD.Domain.DTOs;

/// <summary>
/// Represents prescription detail item data shared across layers.
/// </summary>
public class PrescriptionDetailsDTO
{
    /// <summary>
    /// Gets or sets the unique prescription detail identifier.
    /// </summary>
    public int PrescDetlId { get; set; }

    /// <summary>
    /// Gets or sets the related prescription identifier.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "PrescId must be greater than 0.")]
    public int PrescId { get; set; }

    /// <summary>
    /// Gets or sets the medicine name.
    /// </summary>
    [Required(ErrorMessage = "Medicinename is required.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Medicinename must be between 2 and 150 characters.")]
    public string Medicinename { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the prescribed dose instructions.
    /// </summary>
    [Required(ErrorMessage = "Dose is required.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Dose must be between 1 and 100 characters.")]
    public string Dose { get; set; } = string.Empty;
}
