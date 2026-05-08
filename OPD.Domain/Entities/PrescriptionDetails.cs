namespace OPD.Domain.Entities;

/// <summary>
/// Represents an item in a prescription.
/// </summary>
public class PrescriptionDetails
{
    /// <summary>
    /// Gets or sets the unique prescription detail identifier.
    /// </summary>
    public int PrescDetlId { get; set; }

    /// <summary>
    /// Gets or sets the related prescription identifier.
    /// </summary>
    public int PrescId { get; set; }

    /// <summary>
    /// Gets or sets the medicine name.
    /// </summary>
    public string Medicinename { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the dose instructions.
    /// </summary>
    public string Dose { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the parent prescription.
    /// </summary>
    public Prescription? Prescription { get; set; }
}
