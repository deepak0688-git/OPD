using AutoMapper;
using OPD.Domain.DTOs;
using OPD.Domain.Entities;
using OPD.Infrastructure.Repositories.Interfaces;
using OPD.Service.Interfaces;

namespace OPD.Service.Services;

/// <summary>
/// Provides user business operations.
/// </summary>
public class UsersService : IUsersService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public UsersService(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<UsersDTO>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = await _userRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<UsersDTO>>(users);
    }

    public async Task<UsersDTO?> GetByIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        return user is null ? null : _mapper.Map<UsersDTO>(user);
    }

    public async Task<UsersDTO?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(email, cancellationToken);
        return user is null ? null : _mapper.Map<UsersDTO>(user);
    }

    public async Task<UsersDTO> CreateAsync(UsersDTO usersDto, CancellationToken cancellationToken = default)
    {
        var user = _mapper.Map<User>(usersDto);

        await _userRepository.AddAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<UsersDTO>(user);
    }

    public async Task<bool> UpdateAsync(int userId, UsersDTO usersDto, CancellationToken cancellationToken = default)
    {
        var existingUser = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (existingUser is null)
        {
            return false;
        }

        _mapper.Map(usersDto, existingUser);

        _userRepository.Update(existingUser);
        await _userRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(int userId, CancellationToken cancellationToken = default)
    {
        var existingUser = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (existingUser is null)
        {
            return false;
        }

        _userRepository.Delete(existingUser);
        await _userRepository.SaveChangesAsync(cancellationToken);

        return true;
    }
}
