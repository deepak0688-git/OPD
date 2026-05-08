using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OPD.Domain.DTOs;
using OPD.Service.Interfaces;

namespace OPD.API.Controllers;

/// <summary>
/// Handles user management endpoints.
/// </summary>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUsersService _usersService;

    public UsersController(IUsersService usersService)
    {
        _usersService = usersService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UsersDTO>>> GetAll(CancellationToken cancellationToken)
    {
        var users = await _usersService.GetAllAsync(cancellationToken);
        return Ok(users);
    }

    [HttpGet("{userId:int}")]
    public async Task<ActionResult<UsersDTO>> GetById(int userId, CancellationToken cancellationToken)
    {
        var user = await _usersService.GetByIdAsync(userId, cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpGet("by-email")]
    public async Task<ActionResult<UsersDTO>> GetByEmail([FromQuery] string email, CancellationToken cancellationToken)
    {
        var user = await _usersService.GetByEmailAsync(email, cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult<UsersDTO>> Create([FromBody] UsersDTO usersDto, CancellationToken cancellationToken)
    {
        var created = await _usersService.CreateAsync(usersDto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { userId = created.UserId }, created);
    }

    [HttpPut("{userId:int}")]
    public async Task<IActionResult> Update(int userId, [FromBody] UsersDTO usersDto, CancellationToken cancellationToken)
    {
        var updated = await _usersService.UpdateAsync(userId, usersDto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{userId:int}")]
    public async Task<IActionResult> Delete(int userId, CancellationToken cancellationToken)
    {
        var deleted = await _usersService.DeleteAsync(userId, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
