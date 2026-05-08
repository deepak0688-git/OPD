using OPD.Domain.DTOs;

namespace OPD.Service.Interfaces;

/// <summary>
/// Defines medicine service operations.
/// </summary>
public interface IMedicineService
{
    Task<IReadOnlyList<MedicineDTO>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<MedicineDTO?> GetByIdAsync(int medId, CancellationToken cancellationToken = default);
    Task<MedicineDTO> CreateAsync(MedicineDTO medicineDto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int medId, MedicineDTO medicineDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int medId, CancellationToken cancellationToken = default);
}
