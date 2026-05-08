using Microsoft.EntityFrameworkCore;
using OPD.Domain.DTOs;
using OPD.Domain.Entities;
using OPD.Infrastructure.Data;
using OPD.Infrastructure.Repositories.Interfaces;
using OPD.Infrastructure.Repositories.Models;

namespace OPD.Infrastructure.Repositories.Implementations;

/// <summary>
/// Doctor repository implementation.
/// </summary>
public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
{
    public DoctorRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<IReadOnlyList<DoctorSlotAvailability>> GetAvailableDoctorSlotsAsync(
        DateTime appointmentDate,
        string specialty,
        int? excludeAppointmentId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedDate = appointmentDate.Date;

        var doctors = await Context.Doctors
            .AsNoTracking()
            .Where(d => d.Specialty == specialty)
            .ToListAsync(cancellationToken);

        var bookedSlots = await Context.Appointments
            .AsNoTracking()
            .Where(a => a.AppointmentDate.Date == normalizedDate
                && a.Status != "Cancelled"
                && (!excludeAppointmentId.HasValue || a.AppointmentId != excludeAppointmentId.Value))
            .Select(a => new { a.DoctorId, a.Timeslot })
            .ToListAsync(cancellationToken);

        var slotSet = bookedSlots
            .ToHashSet();

        var result = new List<DoctorSlotAvailability>();
        var allSlots = Enum.GetValues<AppointmentTimeslot>()
            .Where(slot => slot.ToString().StartsWith("Slot", StringComparison.Ordinal))
            .OrderBy(slot => slot)
            .ToArray();

        foreach (var doctor in doctors)
        {
            foreach (var slot in allSlots)
            {
                if (slotSet.Contains(new { doctor.DoctorId, Timeslot = slot }))
                {
                    continue;
                }

                result.Add(new DoctorSlotAvailability
                {
                    DoctorId = doctor.DoctorId,
                    DoctorName = doctor.Name,
                    Specialty = doctor.Specialty,
                    AppointmentDate = normalizedDate,
                    Timeslot = slot
                });
            }
        }

        return result;
    }
}
