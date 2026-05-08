using OPD.Domain.DTOs;

namespace OPD.Infrastructure.Repositories.Models;

/// <summary>
/// Represents doctor slot availability details for appointment booking.
/// </summary>
public class DoctorSlotAvailability
{
    /// <summary>
    /// Gets or sets doctor identifier.
    /// </summary>
    public int DoctorId { get; set; }

    /// <summary>
    /// Gets or sets doctor name.
    /// </summary>
    public string DoctorName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets doctor specialty.
    /// </summary>
    public string Specialty { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets appointment date.
    /// </summary>
    public DateTime AppointmentDate { get; set; }

    /// <summary>
    /// Gets or sets available timeslot.
    /// </summary>
    public AppointmentTimeslot Timeslot { get; set; }
}
