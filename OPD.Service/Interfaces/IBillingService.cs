using OPD.Domain.DTOs;

namespace OPD.Service.Interfaces;

/// <summary>
/// Defines billing service operations.
/// </summary>
public interface IBillingService
{
    Task<IReadOnlyList<BillingDTO>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<BillingDTO?> GetByIdAsync(int billId, CancellationToken cancellationToken = default);
    Task<BillingDTO> CreateAsync(BillingDTO billingDto, int quantity, decimal price, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int billId, BillingDTO billingDto, int quantity, decimal price, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int billId, CancellationToken cancellationToken = default);
    decimal CalculateBillAmount(int quantity, decimal price);
}
