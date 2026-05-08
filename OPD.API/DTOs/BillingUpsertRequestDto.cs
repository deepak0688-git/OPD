using System.ComponentModel.DataAnnotations;
using OPD.Domain.DTOs;

namespace OPD.API.DTOs;

/// <summary>
/// Represents billing create/update payload with calculation inputs.
/// </summary>
public class BillingUpsertRequestDto
{
    /// <summary>
    /// Gets or sets billing DTO payload.
    /// </summary>
    [Required]
    public BillingDTO Billing { get; set; } = new();

    /// <summary>
    /// Gets or sets quantity used for amount calculation.
    /// </summary>
    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    /// <summary>
    /// Gets or sets unit price used for amount calculation.
    /// </summary>
    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal Price { get; set; }
}
