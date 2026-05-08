using System.ComponentModel.DataAnnotations;

namespace OPD.UI.Models;

/// <summary>
/// Represents prescription data used by the UI for CRUD operations.
/// </summary>
public sealed class PrescriptionModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Prescription Id must be greater than 0.")]
    public int PrescId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a patient.")]
    public int PatientId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a doctor.")]
    public int DoctorId { get; set; }

    [Required(ErrorMessage = "Diagnosis is required.")]
    [StringLength(500, MinimumLength = 3, ErrorMessage = "Diagnosis must be between 3 and 500 characters.")]
    public string Diagnosis { get; set; } = string.Empty;

    [Required(ErrorMessage = "Treatment is required.")]
    [StringLength(1000, MinimumLength = 3, ErrorMessage = "Treatment must be between 3 and 1000 characters.")]
    public string Treatment { get; set; } = string.Empty;
}
