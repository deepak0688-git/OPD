using System.ComponentModel.DataAnnotations;

namespace OPD.UI.Models;

/// <summary>
/// Represents appointment data used by the UI booking screen.
/// </summary>
public sealed class AppointmentModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Appointment Id must be greater than 0.")]
    public int AppointmentId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a patient.")]
    public int PatientId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a doctor.")]
    public int DoctorId { get; set; }

    [Required(ErrorMessage = "Appointment date is required.")]
    [DataType(DataType.Date)]
    public DateTime AppointmentDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Please select a timeslot.")]
    public AppointmentTimeslot Timeslot { get; set; } = AppointmentTimeslot.Slot0900;

    public string Status { get; set; } = "Scheduled";
}

public enum AppointmentTimeslot
{
    Morning = 1,
    Evening = 2,
    Slot0900 = 3,
    Slot0930 = 4,
    Slot1000 = 5,
    Slot1030 = 6,
    Slot1100 = 7,
    Slot1130 = 8,
    Slot1200 = 9,
    Slot1230 = 10,
    Slot1300 = 11,
    Slot1330 = 12,
    Slot1400 = 13,
    Slot1430 = 14,
    Slot1500 = 15,
    Slot1530 = 16,
    Slot1600 = 17,
    Slot1630 = 18,
    Slot1700 = 19,
    Slot1730 = 20,
    Slot1800 = 21,
    Slot1830 = 22,
    Slot1900 = 23,
    Slot1930 = 24
}
