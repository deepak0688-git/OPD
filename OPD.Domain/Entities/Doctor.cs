namespace OPD.Domain.Entities;

/// <summary>
/// Represents a doctor in the OPD management system.
/// </summary>
public class Doctor
{
    /// <summary>
    /// Gets or sets the unique doctor identifier.
    /// </summary>
    public int DoctorId { get; set; }

    /// <summary>
    /// Gets or sets the doctor's full name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the doctor's email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the doctor's mobile number.
    /// </summary>
    public string Mobile { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the doctor's specialty.
    /// </summary>
    public string Specialty { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the linked user account identifier for this doctor.
    /// </summary>
    public int? UserId { get; set; }

    /// <summary>
    /// Gets or sets the linked user account.
    /// </summary>
    public User? User { get; set; }

    /// <summary>
    /// Gets or sets the patients assigned to this doctor.
    /// </summary>
    public ICollection<Patient> Patients { get; set; } = new List<Patient>();

    /// <summary>
    /// Gets or sets appointments handled by this doctor.
    /// </summary>
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    /// <summary>
    /// Gets or sets prescriptions issued by this doctor.
    /// </summary>
    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}
