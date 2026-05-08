using System.ComponentModel.DataAnnotations;

namespace OPD.UI.Models;

/// <summary>
/// Represents medicine data used by the UI for CRUD operations.
/// </summary>
public sealed class MedicineModel : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "Medicine Id must be greater than 0.")]
    public int MedId { get; set; }

    [Required(ErrorMessage = "Medicine name is required.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Medicine name must be between 2 and 150 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Manufacturing date is required.")]
    [DataType(DataType.Date)]
    public DateTime MfgDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Expiry date is required.")]
    [DataType(DataType.Date)]
    public DateTime ExpDate { get; set; } = DateTime.Today.AddYears(1);

    [Range(0, 100000, ErrorMessage = "Quantity must be between 0 and 100000.")]
    public int Quantity { get; set; }

    [Range(typeof(decimal), "0.01", "999999.99", ErrorMessage = "Price must be between 0.01 and 999999.99.")]
    public decimal Price { get; set; } = 1.00m;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ExpDate <= MfgDate)
        {
            yield return new ValidationResult(
                "Expiry date must be later than manufacturing date.",
                new[] { nameof(ExpDate), nameof(MfgDate) });
        }
    }
}
