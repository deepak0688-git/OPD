using OPD.Domain.DTOs;

namespace OPD.Service.Interfaces;

/// <summary>
/// Defines prescription service operations.
/// </summary>
public interface IPrescriptionService
{
    Task<IReadOnlyList<PrescriptionDTO>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PrescriptionDTO?> GetByIdAsync(int prescId, CancellationToken cancellationToken = default);
    Task<PrescriptionDTO> CreateAsync(PrescriptionDTO prescriptionDto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int prescId, PrescriptionDTO prescriptionDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int prescId, CancellationToken cancellationToken = default);
}
