using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OPD.Domain.Constants;
using OPD.Domain.DTOs;
using OPD.Service.Interfaces;

namespace OPD.API.Controllers;

/// <summary>
/// Handles prescription detail management endpoints.
/// </summary>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class PrescriptionDetailsController : ControllerBase
{
    private readonly IPrescriptionDetailsService _prescriptionDetailsService;

    public PrescriptionDetailsController(IPrescriptionDetailsService prescriptionDetailsService)
    {
        _prescriptionDetailsService = prescriptionDetailsService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PrescriptionDetailsDTO>>> GetAll(CancellationToken cancellationToken)
    {
        var details = await _prescriptionDetailsService.GetAllAsync(cancellationToken);
        return Ok(details);
    }

    [HttpGet("{prescDetlId:int}")]
    public async Task<ActionResult<PrescriptionDetailsDTO>> GetById(int prescDetlId, CancellationToken cancellationToken)
    {
        var detail = await _prescriptionDetailsService.GetByIdAsync(prescDetlId, cancellationToken);
        return detail is null ? NotFound() : Ok(detail);
    }

    [HttpPost]
    public async Task<ActionResult<PrescriptionDetailsDTO>> Create([FromBody] PrescriptionDetailsDTO detailsDto, CancellationToken cancellationToken)
    {
        if (IsReadOnlyRole())
        {
            return Forbid();
        }

        var created = await _prescriptionDetailsService.CreateAsync(detailsDto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { prescDetlId = created.PrescDetlId }, created);
    }

    [HttpPut("{prescDetlId:int}")]
    public async Task<IActionResult> Update(int prescDetlId, [FromBody] PrescriptionDetailsDTO detailsDto, CancellationToken cancellationToken)
    {
        if (IsReadOnlyRole())
        {
            return Forbid();
        }

        var updated = await _prescriptionDetailsService.UpdateAsync(prescDetlId, detailsDto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{prescDetlId:int}")]
    public async Task<IActionResult> Delete(int prescDetlId, CancellationToken cancellationToken)
    {
        if (IsReadOnlyRole())
        {
            return Forbid();
        }

        var deleted = await _prescriptionDetailsService.DeleteAsync(prescDetlId, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    private bool IsReadOnlyRole()
    {
        return User.IsInRole(UserTypes.Admin) || User.IsInRole(UserTypes.Staff);
    }
}
