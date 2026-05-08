using OPD.Domain.Entities;
using OPD.Infrastructure.Repositories.Models;

namespace OPD.Infrastructure.Repositories.Interfaces;

/// <summary>
/// Defines patient-specific repository operations.
/// </summary>
public interface IPatientRepository : IGenericRepository<Patient>
{
    /// <summary>
    /// Performs optimized lookup by patient name or phone number.
    /// </summary>
    Task<IReadOnlyList<Patient>> FindByNameOrPhoneAsync(string searchText, int take = 25, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns patient basic data and conditionally reveals clinical notes based on role/access.
    /// </summary>
    Task<PatientSecureView?> GetPatientBasicInfoWithAccessControlAsync(int patientId, int requesterUserId, CancellationToken cancellationToken = default);
}
