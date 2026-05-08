using Microsoft.EntityFrameworkCore;
using OPD.Domain.DTOs;
using OPD.Domain.Entities;
using OPD.Infrastructure.Data;
using OPD.Infrastructure.Repositories.Interfaces;

namespace OPD.Infrastructure.Repositories.Implementations;

/// <summary>
/// Appointment repository implementation.
/// </summary>
public class AppointmentRepository : GenericRepository<Appointment>, IAppointmentRepository, lAppointmentRepository
{
    public AppointmentRepository(AppDbContext context)
        : base(context)
    {
    }

    public Task<bool> IsDoctorSlotAvailableAsync(
        int doctorId,
        DateTime appointmentDate,
        AppointmentTimeslot timeslot,
        int? excludeAppointmentId = null,
        CancellationToken cancellationToken = default)
    {
        var targetDate = appointmentDate.Date;

        return Context.Appointments
            .AsNoTracking()
            .Where(a => a.DoctorId == doctorId
                && a.AppointmentDate.Date == targetDate
                && a.Timeslot == timeslot
                && a.Status != "Cancelled")
            .Where(a => !excludeAppointmentId.HasValue || a.AppointmentId != excludeAppointmentId.Value)
            .AnyAsync(cancellationToken)
            .ContinueWith(t => !t.Result, cancellationToken);
    }

    public async Task<bool> CancelAppointmentAsync(int appointmentId, CancellationToken cancellationToken = default)
    {
        var appointment = await Context.Appointments
            .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId, cancellationToken);

        if (appointment is null)
        {
            return false;
        }

        appointment.Status = "Cancelled";
        Context.Appointments.Update(appointment);
        await Context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> RescheduleAppointmentAsync(
        int appointmentId,
        DateTime newDate,
        AppointmentTimeslot newTimeslot,
        CancellationToken cancellationToken = default)
    {
        var appointment = await Context.Appointments
            .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId, cancellationToken);

        if (appointment is null)
        {
            return false;
        }

        var slotAvailable = await IsDoctorSlotAvailableAsync(
            appointment.DoctorId,
            newDate,
            newTimeslot,
            appointmentId,
            cancellationToken);

        if (!slotAvailable)
        {
            return false;
        }

        appointment.AppointmentDate = newDate;
        appointment.Timeslot = newTimeslot;
        appointment.Status = "Rescheduled";
        appointment.RescheduledFromAppointmentId = null;

        Context.Appointments.Update(appointment);
        await Context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
