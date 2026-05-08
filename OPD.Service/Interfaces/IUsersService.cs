using OPD.Domain.DTOs;

namespace OPD.Service.Interfaces;

/// <summary>
/// Defines user service operations.
/// </summary>
public interface IUsersService
{
    Task<IReadOnlyList<UsersDTO>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<UsersDTO?> GetByIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<UsersDTO?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<UsersDTO> CreateAsync(UsersDTO usersDto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int userId, UsersDTO usersDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int userId, CancellationToken cancellationToken = default);
}
