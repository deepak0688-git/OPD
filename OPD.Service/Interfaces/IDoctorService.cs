using OPD.Domain.DTOs;
using OPD.Infrastructure.Repositories.Models;

namespace OPD.Service.Interfaces;

/// <summary>
/// Defines doctor service operations.
/// </summary>
public interface IDoctorService
{
    Task<IReadOnlyList<DoctorDTO>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<DoctorDTO?> GetByIdAsync(int doctorId, CancellationToken cancellationToken = default);
    Task<DoctorDTO> CreateAsync(DoctorDTO doctorDto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int doctorId, DoctorDTO doctorDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int doctorId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DoctorSlotAvailability>> GetAvailableSlotsAsync(
        DateTime appointmentDate,
        string specialty,
        int? excludeAppointmentId = null,
        CancellationToken cancellationToken = default);
}
