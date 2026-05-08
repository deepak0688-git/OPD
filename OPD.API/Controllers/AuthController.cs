using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OPD.API.DTOs;
using OPD.API.Security;
using OPD.Service.Interfaces;

namespace OPD.API.Controllers;

/// <summary>
/// Handles user authentication endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthController(IAuthService authService, IJwtTokenGenerator jwtTokenGenerator)
    {
        _authService = authService;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    /// <summary>
    /// Authenticates a user and returns a JWT token.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] AuthLoginRequestDto request, CancellationToken cancellationToken)
    {
        var user = await _authService.AuthenticateAsync(request.Email, request.Password, cancellationToken);
        if (user is null)
        {
            return Unauthorized("Invalid credentials.");
        }

        var token = _jwtTokenGenerator.GenerateToken(user);
        return Ok(new AuthResponseDto
        {
            Token = token,
            User = user
        });
    }
}
