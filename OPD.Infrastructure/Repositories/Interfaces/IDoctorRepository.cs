using OPD.Domain.Entities;
using OPD.Infrastructure.Repositories.Models;

namespace OPD.Infrastructure.Repositories.Interfaces;

/// <summary>
/// Defines doctor-specific repository operations.
/// </summary>
public interface IDoctorRepository : IGenericRepository<Doctor>
{
    /// <summary>
    /// Returns available doctor slots for a date and specialty while preventing double-booking.
    /// </summary>
    Task<IReadOnlyList<DoctorSlotAvailability>> GetAvailableDoctorSlotsAsync(
        DateTime appointmentDate,
        string specialty,
        int? excludeAppointmentId = null,
        CancellationToken cancellationToken = default);
}
