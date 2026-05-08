using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using OPD.Domain.DTOs;
using OPD.Infrastructure.Repositories.Interfaces;
using OPD.Service.Interfaces;

namespace OPD.Service.Services;

/// <summary>
/// Provides authentication logic for user sign-in.
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public AuthService(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<UsersDTO?> AuthenticateAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return null;
        }

        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
        if (user is null)
        {
            return null;
        }

        if (!SecurePasswordEquals(password, user.Password))
        {
            return null;
        }

        return _mapper.Map<UsersDTO>(user);
    }

    private static bool SecurePasswordEquals(string providedPassword, string storedPassword)
    {
        var providedBytes = Encoding.UTF8.GetBytes(providedPassword);
        var storedBytes = Encoding.UTF8.GetBytes(storedPassword);

        return CryptographicOperations.FixedTimeEquals(providedBytes, storedBytes);
    }
}
