using OPD.Domain.DTOs;
using OPD.Domain.Entities;

namespace OPD.Infrastructure.Repositories.Interfaces;

/// <summary>
/// Defines appointment-specific repository operations.
/// </summary>
public interface IAppointmentRepository : IGenericRepository<Appointment>
{
    /// <summary>
    /// Checks whether a doctor slot is available for booking.
    /// </summary>
    Task<bool> IsDoctorSlotAvailableAsync(
        int doctorId,
        DateTime appointmentDate,
        AppointmentTimeslot timeslot,
        int? excludeAppointmentId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks an appointment as cancelled.
    /// </summary>
    Task<bool> CancelAppointmentAsync(int appointmentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Re-schedules an existing appointment if the new slot is available.
    /// </summary>
    Task<bool> RescheduleAppointmentAsync(
        int appointmentId,
        DateTime newDate,
        AppointmentTimeslot newTimeslot,
        CancellationToken cancellationToken = default);
}
