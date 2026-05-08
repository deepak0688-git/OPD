using OPD.Domain.DTOs;
using OPD.Infrastructure.Repositories.Models;

namespace OPD.Service.Interfaces;

/// <summary>
/// Defines patient service operations.
/// </summary>
public interface IPatientService
{
    Task<IReadOnlyList<PatientDTO>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PatientDTO?> GetByIdAsync(int patientId, CancellationToken cancellationToken = default);
    Task<PatientDTO> CreateAsync(PatientDTO patientDto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int patientId, PatientDTO patientDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int patientId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PatientDTO>> SearchByNameOrPhoneAsync(string searchText, int take = 25, CancellationToken cancellationToken = default);
    Task<PatientSecureView?> GetPatientBasicInfoWithAccessControlAsync(int patientId, int requesterUserId, CancellationToken cancellationToken = default);
}
