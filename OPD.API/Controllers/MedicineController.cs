using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OPD.Domain.DTOs;
using OPD.Service.Interfaces;

namespace OPD.API.Controllers;

/// <summary>
/// Handles medicine management endpoints.
/// </summary>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class MedicineController : ControllerBase
{
    private readonly IMedicineService _medicineService;

    public MedicineController(IMedicineService medicineService)
    {
        _medicineService = medicineService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MedicineDTO>>> GetAll(CancellationToken cancellationToken)
    {
        var medicines = await _medicineService.GetAllAsync(cancellationToken);
        return Ok(medicines);
    }

    [HttpGet("{medId:int}")]
    public async Task<ActionResult<MedicineDTO>> GetById(int medId, CancellationToken cancellationToken)
    {
        var medicine = await _medicineService.GetByIdAsync(medId, cancellationToken);
        return medicine is null ? NotFound() : Ok(medicine);
    }

    [HttpPost]
    public async Task<ActionResult<MedicineDTO>> Create([FromBody] MedicineDTO medicineDto, CancellationToken cancellationToken)
    {
        var created = await _medicineService.CreateAsync(medicineDto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { medId = created.MedId }, created);
    }

    [HttpPut("{medId:int}")]
    public async Task<IActionResult> Update(int medId, [FromBody] MedicineDTO medicineDto, CancellationToken cancellationToken)
    {
        var updated = await _medicineService.UpdateAsync(medId, medicineDto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{medId:int}")]
    public async Task<IActionResult> Delete(int medId, CancellationToken cancellationToken)
    {
        var deleted = await _medicineService.DeleteAsync(medId, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
