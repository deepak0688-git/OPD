using AutoMapper;
using OPD.Domain.DTOs;
using OPD.Domain.Entities;
using OPD.Infrastructure.Repositories.Interfaces;
using OPD.Infrastructure.Repositories.Models;
using OPD.Service.Interfaces;

namespace OPD.Service.Services;

/// <summary>
/// Provides patient business operations.
/// </summary>
public class PatientService : IPatientService
{
    private readonly IPatientRepository _patientRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public PatientService(
        IPatientRepository patientRepository,
        IDoctorRepository doctorRepository,
        IUserRepository userRepository,
        IMapper mapper)
    {
        _patientRepository = patientRepository;
        _doctorRepository = doctorRepository;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<PatientDTO>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var patients = await _patientRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<PatientDTO>>(patients);
    }

    public async Task<PatientDTO?> GetByIdAsync(int patientId, CancellationToken cancellationToken = default)
    {
        var patient = await _patientRepository.GetByIdAsync(patientId, cancellationToken);
        return patient is null ? null : _mapper.Map<PatientDTO>(patient);
    }

    public async Task<PatientDTO> CreateAsync(PatientDTO patientDto, CancellationToken cancellationToken = default)
    {
        var patient = _mapper.Map<Patient>(patientDto);

        patient.DoctorId = await ResolveDoctorIdAsync(cancellationToken);
        patient.UserId = await ResolveUserIdAsync(cancellationToken);

        await _patientRepository.AddAsync(patient, cancellationToken);
        await _patientRepository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<PatientDTO>(patient);
    }

    public async Task<bool> UpdateAsync(int patientId, PatientDTO patientDto, CancellationToken cancellationToken = default)
    {
        var existingPatient = await _patientRepository.GetByIdAsync(patientId, cancellationToken);
        if (existingPatient is null)
        {
            return false;
        }

        existingPatient.Name = patientDto.Name;
        existingPatient.Mobile = patientDto.Mobile;
        existingPatient.Email = patientDto.Email;
        existingPatient.City = patientDto.City;

        _patientRepository.Update(existingPatient);
        await _patientRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(int patientId, CancellationToken cancellationToken = default)
    {
        var existingPatient = await _patientRepository.GetByIdAsync(patientId, cancellationToken);
        if (existingPatient is null)
        {
            return false;
        }

        _patientRepository.Delete(existingPatient);
        await _patientRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<IReadOnlyList<PatientDTO>> SearchByNameOrPhoneAsync(string searchText, int take = 25, CancellationToken cancellationToken = default)
    {
        var patients = await _patientRepository.FindByNameOrPhoneAsync(searchText, take, cancellationToken);
        return _mapper.Map<IReadOnlyList<PatientDTO>>(patients);
    }

    public Task<PatientSecureView?> GetPatientBasicInfoWithAccessControlAsync(int patientId, int requesterUserId, CancellationToken cancellationToken = default)
    {
        return _patientRepository.GetPatientBasicInfoWithAccessControlAsync(patientId, requesterUserId, cancellationToken);
    }

    private async Task<int> ResolveDoctorIdAsync(CancellationToken cancellationToken)
    {
        var doctors = await _doctorRepository.GetAllAsync(cancellationToken);
        var doctor = doctors.FirstOrDefault() ?? throw new InvalidOperationException("At least one doctor is required before creating a patient.");
        return doctor.DoctorId;
    }

    private async Task<int> ResolveUserIdAsync(CancellationToken cancellationToken)
    {
        var users = await _userRepository.GetAllAsync(cancellationToken);
        var user = users.FirstOrDefault() ?? throw new InvalidOperationException("At least one user is required before creating a patient.");
        return user.UserId;
    }
}
