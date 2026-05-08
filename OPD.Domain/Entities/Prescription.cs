namespace OPD.Domain.Entities;

/// <summary>
/// Represents a prescription issued for a patient.
/// </summary>
public class Prescription
{
    /// <summary>
    /// Gets or sets the unique prescription identifier.
    /// </summary>
    public int PrescId { get; set; }

    /// <summary>
    /// Gets or sets the related patient identifier.
    /// </summary>
    public int PatientId { get; set; }

    /// <summary>
    /// Gets or sets the related doctor identifier.
    /// </summary>
    public int DoctorId { get; set; }

    /// <summary>
    /// Gets or sets the diagnosis summary.
    /// </summary>
    public string Diagnosis { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the treatment details.
    /// </summary>
    public string Treatment { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the related patient.
    /// </summary>
    public Patient? Patient { get; set; }

    /// <summary>
    /// Gets or sets the related doctor.
    /// </summary>
    public Doctor? Doctor { get; set; }

    /// <summary>
    /// Gets or sets prescription detail lines.
    /// </summary>
    public ICollection<PrescriptionDetails> PrescriptionDetails { get; set; } = new List<PrescriptionDetails>();
}
