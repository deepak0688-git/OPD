using System.ComponentModel.DataAnnotations;

namespace OPD.UI.Models;

/// <summary>
/// Represents prescription detail data used by the UI for CRUD operations.
/// </summary>
public sealed class PrescriptionDetailsModel
{
    public int PrescDetlId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a prescription.")]
    public int PrescId { get; set; }

    [Required(ErrorMessage = "Medicine name is required.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Medicine name must be between 2 and 150 characters.")]
    public string Medicinename { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Dose must be no more than 100 characters.")]
    public string Dose { get; set; } = string.Empty;
}
