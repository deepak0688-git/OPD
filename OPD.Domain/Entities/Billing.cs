namespace OPD.Domain.Entities;

/// <summary>
/// Represents a billing record for a patient appointment.
/// </summary>
public class Billing
{
    /// <summary>
    /// Gets or sets the unique billing identifier.
    /// </summary>
    public int BillingId { get; set; }

    /// <summary>
    /// Gets or sets the related patient identifier.
    /// </summary>
    public int PatientId { get; set; }

    /// <summary>
    /// Gets or sets the related appointment identifier.
    /// </summary>
    public int AppointmentId { get; set; }

    /// <summary>
    /// Gets or sets the billed amount.
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Gets or sets the billing date.
    /// </summary>
    public DateTime BillingDate { get; set; }

    /// <summary>
    /// Gets or sets the paid date when the bill is settled.
    /// </summary>
    public DateTime? PaidDate { get; set; }

    /// <summary>
    /// Gets or sets the billing status.
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the doctor's share (60% of total bill amount).
    /// </summary>
    public decimal DoctorShare { get; set; }

    /// <summary>
    /// Gets or sets the related patient.
    /// </summary>
    public Patient? Patient { get; set; }

    /// <summary>
    /// Gets or sets the related appointment.
    /// </summary>
    public Appointment? Appointment { get; set; }
}
