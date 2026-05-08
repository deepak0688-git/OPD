namespace OPD.Domain.Entities;

/// <summary>
/// Represents medicine information associated with a patient.
/// </summary>
public class Medicine
{
    /// <summary>
    /// Gets or sets the unique medicine identifier.
    /// </summary>
    public int MedId { get; set; }

    /// <summary>
    /// Gets or sets the medicine name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the medicine manufacturing date.
    /// </summary>
    public DateTime MfgDate { get; set; }

    /// <summary>
    /// Gets or sets the medicine expiry date.
    /// </summary>
    public DateTime ExpDate { get; set; }

    /// <summary>
    /// Gets or sets the available quantity.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Gets or sets the medicine unit price.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Gets or sets the related patient identifier.
    /// </summary>
    public int PatientId { get; set; }

    /// <summary>
    /// Gets or sets the related patient.
    /// </summary>
    public Patient? Patient { get; set; }
}
