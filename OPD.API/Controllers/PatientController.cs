using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OPD.Domain.DTOs;
using OPD.Infrastructure.Repositories.Models;
using OPD.Service.Interfaces;

namespace OPD.API.Controllers;

/// <summary>
/// Handles patient management endpoints.
/// </summary>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class PatientController : ControllerBase
{
    private readonly IPatientService _patientService;

    public PatientController(IPatientService patientService)
    {
        _patientService = patientService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PatientDTO>>> GetAll(CancellationToken cancellationToken)
    {
        var patients = await _patientService.GetAllAsync(cancellationToken);
        return Ok(patients);
    }

    [HttpGet("{patientId:int}")]
    public async Task<ActionResult<PatientDTO>> GetById(int patientId, CancellationToken cancellationToken)
    {
        var patient = await _patientService.GetByIdAsync(patientId, cancellationToken);
        return patient is null ? NotFound() : Ok(patient);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyList<PatientDTO>>> Search(
        [FromQuery] string searchText,
        [FromQuery] int take = 25,
        CancellationToken cancellationToken = default)
    {
        var patients = await _patientService.SearchByNameOrPhoneAsync(searchText, take, cancellationToken);
        return Ok(patients);
    }

    [HttpGet("{patientId:int}/secure-view")]
    public async Task<ActionResult<PatientSecureView>> GetSecureView(int patientId, [FromQuery] int requesterUserId, CancellationToken cancellationToken)
    {
        var secureView = await _patientService.GetPatientBasicInfoWithAccessControlAsync(patientId, requesterUserId, cancellationToken);
        return secureView is null ? NotFound() : Ok(secureView);
    }

    [HttpPost]
    public async Task<ActionResult<PatientDTO>> Create([FromBody] PatientDTO patientDto, CancellationToken cancellationToken)
    {
        var created = await _patientService.CreateAsync(patientDto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { patientId = created.PatientId }, created);
    }

    [HttpPut("{patientId:int}")]
    public async Task<IActionResult> Update(int patientId, [FromBody] PatientDTO patientDto, CancellationToken cancellationToken)
    {
        var updated = await _patientService.UpdateAsync(patientId, patientDto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{patientId:int}")]
    public async Task<IActionResult> Delete(int patientId, CancellationToken cancellationToken)
    {
        var deleted = await _patientService.DeleteAsync(patientId, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
