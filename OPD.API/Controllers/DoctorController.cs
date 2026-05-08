using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OPD.Domain.DTOs;
using OPD.Infrastructure.Repositories.Models;
using OPD.Service.Interfaces;

namespace OPD.API.Controllers;

/// <summary>
/// Handles doctor management endpoints.
/// </summary>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class DoctorController : ControllerBase
{
    private readonly IDoctorService _doctorService;

    public DoctorController(IDoctorService doctorService)
    {
        _doctorService = doctorService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DoctorDTO>>> GetAll(CancellationToken cancellationToken)
    {
        var doctors = await _doctorService.GetAllAsync(cancellationToken);
        return Ok(doctors);
    }

    [HttpGet("{doctorId:int}")]
    public async Task<ActionResult<DoctorDTO>> GetById(int doctorId, CancellationToken cancellationToken)
    {
        var doctor = await _doctorService.GetByIdAsync(doctorId, cancellationToken);
        return doctor is null ? NotFound() : Ok(doctor);
    }

    [HttpPost]
    public async Task<ActionResult<DoctorDTO>> Create([FromBody] DoctorDTO doctorDto, CancellationToken cancellationToken)
    {
        var created = await _doctorService.CreateAsync(doctorDto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { doctorId = created.DoctorId }, created);
    }

    [HttpPut("{doctorId:int}")]
    public async Task<IActionResult> Update(int doctorId, [FromBody] DoctorDTO doctorDto, CancellationToken cancellationToken)
    {
        var updated = await _doctorService.UpdateAsync(doctorId, doctorDto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{doctorId:int}")]
    public async Task<IActionResult> Delete(int doctorId, CancellationToken cancellationToken)
    {
        var deleted = await _doctorService.DeleteAsync(doctorId, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("available-slots")]
    public async Task<ActionResult<IReadOnlyList<DoctorSlotAvailability>>> GetAvailableSlots(
        [FromQuery] DateTime appointmentDate,
        [FromQuery] string specialty,
        [FromQuery] int? excludeAppointmentId,
        CancellationToken cancellationToken)
    {
        var slots = await _doctorService.GetAvailableSlotsAsync(appointmentDate, specialty, excludeAppointmentId, cancellationToken);
        return Ok(slots);
    }
}
