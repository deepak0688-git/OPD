using AutoMapper;
using OPD.Domain.DTOs;
using OPD.Domain.Entities;
using OPD.Infrastructure.Repositories.Interfaces;
using OPD.Infrastructure.Repositories.Models;
using OPD.Service.Interfaces;

namespace OPD.Service.Services;

/// <summary>
/// Provides doctor business operations.
/// </summary>
public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IMapper _mapper;

    public DoctorService(IDoctorRepository doctorRepository, IMapper mapper)
    {
        _doctorRepository = doctorRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<DoctorDTO>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var doctors = await _doctorRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<DoctorDTO>>(doctors);
    }

    public async Task<DoctorDTO?> GetByIdAsync(int doctorId, CancellationToken cancellationToken = default)
    {
        var doctor = await _doctorRepository.GetByIdAsync(doctorId, cancellationToken);
        return doctor is null ? null : _mapper.Map<DoctorDTO>(doctor);
    }

    public async Task<DoctorDTO> CreateAsync(DoctorDTO doctorDto, CancellationToken cancellationToken = default)
    {
        var doctor = _mapper.Map<Doctor>(doctorDto);
        if (string.IsNullOrWhiteSpace(doctor.Specialty))
        {
            doctor.Specialty = "General Medicine";
        }

        await _doctorRepository.AddAsync(doctor, cancellationToken);
        await _doctorRepository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<DoctorDTO>(doctor);
    }

    public async Task<bool> UpdateAsync(int doctorId, DoctorDTO doctorDto, CancellationToken cancellationToken = default)
    {
        var existingDoctor = await _doctorRepository.GetByIdAsync(doctorId, cancellationToken);
        if (existingDoctor is null)
        {
            return false;
        }

        _mapper.Map(doctorDto, existingDoctor);
        if (string.IsNullOrWhiteSpace(existingDoctor.Specialty))
        {
            existingDoctor.Specialty = "General Medicine";
        }

        _doctorRepository.Update(existingDoctor);
        await _doctorRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(int doctorId, CancellationToken cancellationToken = default)
    {
        var existingDoctor = await _doctorRepository.GetByIdAsync(doctorId, cancellationToken);
        if (existingDoctor is null)
        {
            return false;
        }

        _doctorRepository.Delete(existingDoctor);
        await _doctorRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    public Task<IReadOnlyList<DoctorSlotAvailability>> GetAvailableSlotsAsync(
        DateTime appointmentDate,
        string specialty,
        int? excludeAppointmentId = null,
        CancellationToken cancellationToken = default)
    {
        return _doctorRepository.GetAvailableDoctorSlotsAsync(appointmentDate, specialty, excludeAppointmentId, cancellationToken);
    }
}
