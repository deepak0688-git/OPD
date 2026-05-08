using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OPD.API.DTOs;
using OPD.Domain.DTOs;
using OPD.Service.Interfaces;

namespace OPD.API.Controllers;

/// <summary>
/// Handles billing management endpoints.
/// </summary>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class BillingController : ControllerBase
{
    private readonly IBillingService _billingService;

    public BillingController(IBillingService billingService)
    {
        _billingService = billingService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BillingDTO>>> GetAll(CancellationToken cancellationToken)
    {
        var bills = await _billingService.GetAllAsync(cancellationToken);
        return Ok(bills);
    }

    [HttpGet("{billId:int}")]
    public async Task<ActionResult<BillingDTO>> GetById(int billId, CancellationToken cancellationToken)
    {
        var bill = await _billingService.GetByIdAsync(billId, cancellationToken);
        return bill is null ? NotFound() : Ok(bill);
    }

    [HttpPost]
    public async Task<ActionResult<BillingDTO>> Create([FromBody] BillingUpsertRequestDto request, CancellationToken cancellationToken)
    {
        var created = await _billingService.CreateAsync(request.Billing, request.Quantity, request.Price, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { billId = created.BillId }, created);
    }

    [HttpPut("{billId:int}")]
    public async Task<IActionResult> Update(int billId, [FromBody] BillingUpsertRequestDto request, CancellationToken cancellationToken)
    {
        var updated = await _billingService.UpdateAsync(billId, request.Billing, request.Quantity, request.Price, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{billId:int}")]
    public async Task<IActionResult> Delete(int billId, CancellationToken cancellationToken)
    {
        var deleted = await _billingService.DeleteAsync(billId, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("calculate-amount")]
    public ActionResult<decimal> CalculateAmount([FromQuery] int quantity, [FromQuery] decimal price)
    {
        var amount = _billingService.CalculateBillAmount(quantity, price);
        return Ok(amount);
    }
}
