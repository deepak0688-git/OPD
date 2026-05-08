namespace OPD.Domain.Entities;

/// <summary>
/// Represents a patient in the OPD management system.
/// </summary>
public class Patient
{
    /// <summary>
    /// Gets or sets the unique patient identifier.
    /// </summary>
    public int PatientId { get; set; }

    /// <summary>
    /// Gets or sets the patient's full name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the patient's mobile number.
    /// </summary>
    public string Mobile { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the patient's email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the city where the patient resides.
    /// </summary>
    public string City { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the assigned doctor identifier.
    /// </summary>
    public int DoctorId { get; set; }

    /// <summary>
    /// Gets or sets the related user identifier.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Gets or sets the assigned doctor.
    /// </summary>
    public Doctor? Doctor { get; set; }

    /// <summary>
    /// Gets or sets the related user.
    /// </summary>
    public User? User { get; set; }

    /// <summary>
    /// Gets or sets the patient's appointments.
    /// </summary>
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    /// <summary>
    /// Gets or sets the patient's prescriptions.
    /// </summary>
    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();

    /// <summary>
    /// Gets or sets medicines associated with this patient.
    /// </summary>
    public ICollection<Medicine> Medicines { get; set; } = new List<Medicine>();

    /// <summary>
    /// Gets or sets billing records for this patient.
    /// </summary>
    public ICollection<Billing> Billings { get; set; } = new List<Billing>();
}
