using System.ComponentModel.DataAnnotations;
using OPD.Domain.DTOs;

namespace OPD.API.DTOs;

/// <summary>
/// Represents appointment reschedule request payload.
/// </summary>
public class AppointmentRescheduleRequestDto
{
    /// <summary>
    /// Gets or sets new appointment date.
    /// </summary>
    [Required]
    public DateTime NewDate { get; set; }

    /// <summary>
    /// Gets or sets new timeslot.
    /// </summary>
    [Required]
    [EnumDataType(typeof(AppointmentTimeslot))]
    public AppointmentTimeslot NewTimeslot { get; set; }
}
