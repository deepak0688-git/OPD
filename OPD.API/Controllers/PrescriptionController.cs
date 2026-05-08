using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OPD.Domain.Constants;
using OPD.Domain.DTOs;
using OPD.Service.Interfaces;

namespace OPD.API.Controllers;

/// <summary>
/// Handles prescription management endpoints.
/// </summary>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class PrescriptionController : ControllerBase
{
    private readonly IDoctorService _doctorService;
    private readonly IPrescriptionService _prescriptionService;

    public PrescriptionController(IDoctorService doctorService, IPrescriptionService prescriptionService)
    {
        _doctorService = doctorService;
        _prescriptionService = prescriptionService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PrescriptionDTO>>> GetAll(CancellationToken cancellationToken)
    {
        var prescriptions = await _prescriptionService.GetAllAsync(cancellationToken);

        if (User.IsInRole(UserTypes.Doctor))
        {
            var doctorId = await ResolveLoggedInDoctorIdAsync(cancellationToken);
            if (!doctorId.HasValue)
            {
                return Ok(Array.Empty<PrescriptionDTO>());
            }

            prescriptions = prescriptions.Where(p => p.DoctorId == doctorId.Value).ToList();
        }

        return Ok(prescriptions);
    }

    [HttpGet("{prescId:int}")]
    public async Task<ActionResult<PrescriptionDTO>> GetById(int prescId, CancellationToken cancellationToken)
    {
        var prescription = await _prescriptionService.GetByIdAsync(prescId, cancellationToken);
        return prescription is null ? NotFound() : Ok(prescription);
    }

    [HttpPost]
    public async Task<ActionResult<PrescriptionDTO>> Create([FromBody] PrescriptionDTO prescriptionDto, CancellationToken cancellationToken)
    {
        if (IsReadOnlyRole())
        {
            return Forbid();
        }

        var created = await _prescriptionService.CreateAsync(prescriptionDto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { prescId = created.PrescId }, created);
    }

    [HttpPut("{prescId:int}")]
    public async Task<IActionResult> Update(int prescId, [FromBody] PrescriptionDTO prescriptionDto, CancellationToken cancellationToken)
    {
        if (IsReadOnlyRole())
        {
            return Forbid();
        }

        var updated = await _prescriptionService.UpdateAsync(prescId, prescriptionDto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{prescId:int}")]
    public async Task<IActionResult> Delete(int prescId, CancellationToken cancellationToken)
    {
        if (IsReadOnlyRole())
        {
            return Forbid();
        }

        var deleted = await _prescriptionService.DeleteAsync(prescId, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    private bool IsReadOnlyRole()
    {
        return User.IsInRole(UserTypes.Admin) || User.IsInRole(UserTypes.Staff);
    }

    private async Task<int?> ResolveLoggedInDoctorIdAsync(CancellationToken cancellationToken)
    {
        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier || c.Type == "sub");
        var emailClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email || c.Type == JwtRegisteredClaimNames.Email)?.Value;

        var doctors = await _doctorService.GetAllAsync(cancellationToken);

        if (userIdClaim is not null && int.TryParse(userIdClaim.Value, out var userId))
        {
            var doctor = doctors.FirstOrDefault(d => d.UserId.HasValue && d.UserId.Value == userId);
            if (doctor is not null)
            {
                return doctor.DoctorId;
            }
        }

        if (!string.IsNullOrWhiteSpace(emailClaim))
        {
            var doctor = doctors.FirstOrDefault(d => d.Email.Equals(emailClaim, StringComparison.OrdinalIgnoreCase));
            if (doctor is not null)
            {
                return doctor.DoctorId;
            }
        }

        return null;
    }
}
