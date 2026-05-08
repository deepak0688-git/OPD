using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OPD.API.DTOs;
using OPD.Domain.DTOs;
using OPD.Service.Interfaces;

namespace OPD.API.Controllers;

/// <summary>
/// Handles appointment management endpoints.
/// </summary>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class AppointmentController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AppointmentDTO>>> GetAll(CancellationToken cancellationToken)
    {
        var appointments = await _appointmentService.GetAllAsync(cancellationToken);
        return Ok(appointments);
    }

    [HttpGet("{appointmentId:int}")]
    public async Task<ActionResult<AppointmentDTO>> GetById(int appointmentId, CancellationToken cancellationToken)
    {
        var appointment = await _appointmentService.GetByIdAsync(appointmentId, cancellationToken);
        return appointment is null ? NotFound() : Ok(appointment);
    }

    [HttpGet("slot-available")]
    public async Task<ActionResult<bool>> IsSlotAvailable(
        [FromQuery] int doctorId,
        [FromQuery] DateTime appointmentDate,
        [FromQuery] AppointmentTimeslot timeslot,
        [FromQuery] int? excludeAppointmentId,
        CancellationToken cancellationToken)
    {
        var available = await _appointmentService.IsDoctorSlotAvailableAsync(doctorId, appointmentDate, timeslot, excludeAppointmentId, cancellationToken);
        return Ok(available);
    }

    [HttpPost]
    public async Task<ActionResult<AppointmentDTO>> Create([FromBody] AppointmentDTO appointmentDto, CancellationToken cancellationToken)
    {
        var created = await _appointmentService.CreateAsync(appointmentDto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { appointmentId = created.AppointmentId }, created);
    }

    [HttpPut("{appointmentId:int}")]
    public async Task<IActionResult> Update(int appointmentId, [FromBody] AppointmentDTO appointmentDto, CancellationToken cancellationToken)
    {
        var updated = await _appointmentService.UpdateAsync(appointmentId, appointmentDto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{appointmentId:int}")]
    public async Task<IActionResult> Delete(int appointmentId, CancellationToken cancellationToken)
    {
        var deleted = await _appointmentService.DeleteAsync(appointmentId, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{appointmentId:int}/cancel")]
    public async Task<IActionResult> Cancel(int appointmentId, CancellationToken cancellationToken)
    {
        var cancelled = await _appointmentService.CancelAsync(appointmentId, cancellationToken);
        return cancelled ? NoContent() : NotFound();
    }

    [HttpPost("{appointmentId:int}/reschedule")]
    public async Task<IActionResult> Reschedule(int appointmentId, [FromBody] AppointmentRescheduleRequestDto request, CancellationToken cancellationToken)
    {
        var rescheduled = await _appointmentService.RescheduleAsync(appointmentId, request.NewDate, request.NewTimeslot, cancellationToken);
        return rescheduled ? NoContent() : NotFound();
    }
}
