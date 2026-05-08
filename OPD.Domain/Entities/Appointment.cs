using OPD.Domain.DTOs;

namespace OPD.Domain.Entities;

/// <summary>
/// Represents a patient appointment.
/// </summary>
public class Appointment
{
    /// <summary>
    /// Gets or sets the unique appointment identifier.
    /// </summary>
    public int AppointmentId { get; set; }

    /// <summary>
    /// Gets or sets the related patient identifier.
    /// </summary>
    public int PatientId { get; set; }

    /// <summary>
    /// Gets or sets the related doctor identifier.
    /// </summary>
    public int DoctorId { get; set; }

    /// <summary>
    /// Gets or sets the appointment date and time.
    /// </summary>
    public DateTime AppointmentDate { get; set; }

    /// <summary>
    /// Gets or sets the appointment timeslot.
    /// </summary>
    public AppointmentTimeslot Timeslot { get; set; }

    /// <summary>
    /// Gets or sets the current appointment status.
    /// </summary>
    public string Status { get; set; } = "Scheduled";

    /// <summary>
    /// Gets or sets the source appointment identifier when this appointment is re-scheduled.
    /// </summary>
    public int? RescheduledFromAppointmentId { get; set; }

    /// <summary>
    /// Gets or sets the related patient.
    /// </summary>
    public Patient? Patient { get; set; }

    /// <summary>
    /// Gets or sets the related doctor.
    /// </summary>
    public Doctor? Doctor { get; set; }

    /// <summary>
    /// Gets or sets the billing entries generated for this appointment.
    /// </summary>
    public ICollection<Billing> Billings { get; set; } = new List<Billing>();
}
