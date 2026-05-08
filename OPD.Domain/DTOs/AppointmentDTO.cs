using System.ComponentModel.DataAnnotations;

namespace OPD.Domain.DTOs;

/// <summary>
/// Represents appointment details shared across layers.
/// </summary>
public class AppointmentDTO
{
    /// <summary>
    /// Gets or sets the unique appointment identifier.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "AppointmentId must be greater than 0.")]
    public int AppointmentId { get; set; }

    /// <summary>
    /// Gets or sets the related patient identifier.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "PatientId must be greater than 0.")]
    public int PatientId { get; set; }

    /// <summary>
    /// Gets or sets the related doctor identifier.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "DoctorId must be greater than 0.")]
    public int DoctorId { get; set; }

    /// <summary>
    /// Gets or sets the date and time of the appointment.
    /// </summary>
    [Required(ErrorMessage = "AppointmentDate is required.")]
    [DataType(DataType.DateTime)]
    public DateTime AppointmentDate { get; set; }

    /// <summary>
    /// Gets or sets the appointment timeslot.
    /// </summary>
    [Required(ErrorMessage = "Timeslot is required.")]
    [EnumDataType(typeof(AppointmentTimeslot), ErrorMessage = "Timeslot must be a valid appointment slot.")]
    public AppointmentTimeslot Timeslot { get; set; }

    /// <summary>
    /// Gets or sets the current appointment status.
    /// </summary>
    [Required(ErrorMessage = "Status is required.")]
    [StringLength(50, ErrorMessage = "Status cannot exceed 50 characters.")]
    public string Status { get; set; } = "Scheduled";
}

/// <summary>
/// Represents available appointment timeslots.
/// </summary>
public enum AppointmentTimeslot
{
    /// <summary>
    /// Legacy morning slot value retained for backward compatibility.
    /// </summary>
    Morning = 1,

    /// <summary>
    /// Legacy evening slot value retained for backward compatibility.
    /// </summary>
    Evening = 2,

    /// <summary>
    /// 09:00 AM slot.
    /// </summary>
    Slot0900 = 3,

    /// <summary>
    /// 09:30 AM slot.
    /// </summary>
    Slot0930 = 4,

    /// <summary>
    /// 10:00 AM slot.
    /// </summary>
    Slot1000 = 5,

    /// <summary>
    /// 10:30 AM slot.
    /// </summary>
    Slot1030 = 6,

    /// <summary>
    /// 11:00 AM slot.
    /// </summary>
    Slot1100 = 7,

    /// <summary>
    /// 11:30 AM slot.
    /// </summary>
    Slot1130 = 8,

    /// <summary>
    /// 12:00 PM slot.
    /// </summary>
    Slot1200 = 9,

    /// <summary>
    /// 12:30 PM slot.
    /// </summary>
    Slot1230 = 10,

    /// <summary>
    /// 01:00 PM slot.
    /// </summary>
    Slot1300 = 11,

    /// <summary>
    /// 01:30 PM slot.
    /// </summary>
    Slot1330 = 12,

    /// <summary>
    /// 02:00 PM slot.
    /// </summary>
    Slot1400 = 13,

    /// <summary>
    /// 02:30 PM slot.
    /// </summary>
    Slot1430 = 14,

    /// <summary>
    /// 03:00 PM slot.
    /// </summary>
    Slot1500 = 15,

    /// <summary>
    /// 03:30 PM slot.
    /// </summary>
    Slot1530 = 16,

    /// <summary>
    /// 04:00 PM slot.
    /// </summary>
    Slot1600 = 17,

    /// <summary>
    /// 04:30 PM slot.
    /// </summary>
    Slot1630 = 18,

    /// <summary>
    /// 05:00 PM slot.
    /// </summary>
    Slot1700 = 19,

    /// <summary>
    /// 05:30 PM slot.
    /// </summary>
    Slot1730 = 20,

    /// <summary>
    /// 06:00 PM slot.
    /// </summary>
    Slot1800 = 21,

    /// <summary>
    /// 06:30 PM slot.
    /// </summary>
    Slot1830 = 22,

    /// <summary>
    /// 07:00 PM slot.
    /// </summary>
    Slot1900 = 23,

    /// <summary>
    /// 07:30 PM slot.
    /// </summary>
    Slot1930 = 24
}
