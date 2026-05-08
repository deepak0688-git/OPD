using OPD.Domain.DTOs;

namespace OPD.Service.Interfaces;

/// <summary>
/// Defines appointment service operations.
/// </summary>
public interface IAppointmentService
{
    Task<IReadOnlyList<AppointmentDTO>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<AppointmentDTO?> GetByIdAsync(int appointmentId, CancellationToken cancellationToken = default);
    Task<AppointmentDTO> CreateAsync(AppointmentDTO appointmentDto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int appointmentId, AppointmentDTO appointmentDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int appointmentId, CancellationToken cancellationToken = default);
    Task<bool> IsDoctorSlotAvailableAsync(
        int doctorId,
        DateTime appointmentDate,
        AppointmentTimeslot timeslot,
        int? excludeAppointmentId = null,
        CancellationToken cancellationToken = default);
    Task<bool> CancelAsync(int appointmentId, CancellationToken cancellationToken = default);
    Task<bool> RescheduleAsync(
        int appointmentId,
        DateTime newDate,
        AppointmentTimeslot newTimeslot,
        CancellationToken cancellationToken = default);
}
