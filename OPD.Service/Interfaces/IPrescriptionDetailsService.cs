using OPD.Domain.DTOs;

namespace OPD.Service.Interfaces;

/// <summary>
/// Defines prescription detail service operations.
/// </summary>
public interface IPrescriptionDetailsService
{
    Task<IReadOnlyList<PrescriptionDetailsDTO>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PrescriptionDetailsDTO?> GetByIdAsync(int prescDetlId, CancellationToken cancellationToken = default);
    Task<PrescriptionDetailsDTO> CreateAsync(PrescriptionDetailsDTO prescriptionDetailsDto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int prescDetlId, PrescriptionDetailsDTO prescriptionDetailsDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int prescDetlId, CancellationToken cancellationToken = default);
}
