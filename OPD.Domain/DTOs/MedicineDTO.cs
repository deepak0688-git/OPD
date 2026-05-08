using System.ComponentModel.DataAnnotations;

namespace OPD.Domain.DTOs;

/// <summary>
/// Represents medicine details shared across layers.
/// </summary>
public class MedicineDTO : IValidatableObject
{
    /// <summary>
    /// Gets or sets the unique medicine identifier.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "MedId must be greater than 0.")]
    public int MedId { get; set; }

    /// <summary>
    /// Gets or sets the medicine name.
    /// </summary>
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 150 characters.")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the medicine manufacturing date.
    /// </summary>
    [Required(ErrorMessage = "MfgDate is required.")]
    [DataType(DataType.Date)]
    public DateTime MfgDate { get; set; }

    /// <summary>
    /// Gets or sets the medicine expiry date.
    /// </summary>
    [Required(ErrorMessage = "ExpDate is required.")]
    [DataType(DataType.Date)]
    public DateTime ExpDate { get; set; }

    /// <summary>
    /// Gets or sets the available quantity.
    /// </summary>
    [Range(0, 100000, ErrorMessage = "Quantity must be between 0 and 100000.")]
    public int Quantity { get; set; }

    /// <summary>
    /// Gets or sets the unit price.
    /// </summary>
    [Range(typeof(decimal), "0.01", "999999.99", ErrorMessage = "Price must be between 0.01 and 999999.99.")]
    public decimal Price { get; set; }

    /// <summary>
    /// Validates business rules that cannot be expressed with a single property annotation.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ExpDate <= MfgDate)
        {
            yield return new ValidationResult(
                "ExpDate must be later than MfgDate.",
                new[] { nameof(ExpDate), nameof(MfgDate) });
        }
    }
}
