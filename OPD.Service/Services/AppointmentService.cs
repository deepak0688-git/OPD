using AutoMapper;
using OPD.Domain.DTOs;
using OPD.Domain.Entities;
using OPD.Infrastructure.Repositories.Interfaces;
using OPD.Service.Interfaces;

namespace OPD.Service.Services;

/// <summary>
/// Provides appointment business operations.
/// </summary>
public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IMapper _mapper;

    public AppointmentService(IAppointmentRepository appointmentRepository, IMapper mapper)
    {
        _appointmentRepository = appointmentRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<AppointmentDTO>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var appointments = await _appointmentRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<AppointmentDTO>>(appointments);
    }

    public async Task<AppointmentDTO?> GetByIdAsync(int appointmentId, CancellationToken cancellationToken = default)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(appointmentId, cancellationToken);
        return appointment is null ? null : _mapper.Map<AppointmentDTO>(appointment);
    }

    public async Task<AppointmentDTO> CreateAsync(AppointmentDTO appointmentDto, CancellationToken cancellationToken = default)
    {
        var appointment = _mapper.Map<Appointment>(appointmentDto);
        appointment.AppointmentId = 0;

        await _appointmentRepository.AddAsync(appointment, cancellationToken);
        await _appointmentRepository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<AppointmentDTO>(appointment);
    }

    public async Task<bool> UpdateAsync(int appointmentId, AppointmentDTO appointmentDto, CancellationToken cancellationToken = default)
    {
        var existingAppointment = await _appointmentRepository.GetByIdAsync(appointmentId, cancellationToken);
        if (existingAppointment is null)
        {
            return false;
        }

        _mapper.Map(appointmentDto, existingAppointment);

        _appointmentRepository.Update(existingAppointment);
        await _appointmentRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(int appointmentId, CancellationToken cancellationToken = default)
    {
        var existingAppointment = await _appointmentRepository.GetByIdAsync(appointmentId, cancellationToken);
        if (existingAppointment is null)
        {
            return false;
        }

        _appointmentRepository.Delete(existingAppointment);
        await _appointmentRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    public Task<bool> IsDoctorSlotAvailableAsync(
        int doctorId,
        DateTime appointmentDate,
        AppointmentTimeslot timeslot,
        int? excludeAppointmentId = null,
        CancellationToken cancellationToken = default)
    {
        return _appointmentRepository.IsDoctorSlotAvailableAsync(doctorId, appointmentDate, timeslot, excludeAppointmentId, cancellationToken);
    }

    public Task<bool> CancelAsync(int appointmentId, CancellationToken cancellationToken = default)
    {
        return _appointmentRepository.CancelAppointmentAsync(appointmentId, cancellationToken);
    }

    public Task<bool> RescheduleAsync(
        int appointmentId,
        DateTime newDate,
        AppointmentTimeslot newTimeslot,
        CancellationToken cancellationToken = default)
    {
        return _appointmentRepository.RescheduleAppointmentAsync(appointmentId, newDate, newTimeslot, cancellationToken);
    }
}
