using System.ComponentModel.DataAnnotations;

namespace OPD.Domain.DTOs;

/// <summary>
/// Represents billing details shared across layers.
/// </summary>
public class BillingDTO : IValidatableObject
{
    /// <summary>
    /// Gets or sets the unique bill identifier.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "BillId must be greater than 0.")]
    public int BillId { get; set; }

    /// <summary>
    /// Gets or sets the related patient identifier.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "PatientId must be greater than 0.")]
    public int PatientId { get; set; }

    /// <summary>
    /// Gets or sets the related doctor identifier.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "DoctorId must be greater than 0.")]
    public int DoctorId { get; set; }

    /// <summary>
    /// Gets or sets the bill amount.
    /// </summary>
    [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "BillAmount must be between 0.01 and 99999999.99.")]
    public decimal BillAmount { get; set; }

    /// <summary>
    /// Gets or sets the doctor's share (60% of total bill amount).
    /// </summary>
    [Range(typeof(decimal), "0.00", "99999999.99", ErrorMessage = "DoctorShare must be between 0.00 and 99999999.99.")]
    public decimal DoctorShare { get; set; }

    /// <summary>
    /// Gets or sets the billing status.
    /// </summary>
    [Required(ErrorMessage = "Status is required.")]
    [StringLength(20, MinimumLength = 3, ErrorMessage = "Status must be between 3 and 20 characters.")]
    [RegularExpression("^(Pending|Paid|Cancelled)$", ErrorMessage = "Status must be Pending, Paid, or Cancelled.")]
    public string Status { get; set; } = "Pending";

    /// <summary>
    /// Gets or sets the bill creation date.
    /// </summary>
    [Required(ErrorMessage = "BillDate is required.")]
    [DataType(DataType.DateTime)]
    public DateTime BillDate { get; set; }

    /// <summary>
    /// Gets or sets the payment date when the bill is paid.
    /// </summary>
    [DataType(DataType.DateTime)]
    public DateTime? PaidDate { get; set; }

    /// <summary>
    /// Validates business rules across multiple properties.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.Equals(Status, "Paid", StringComparison.OrdinalIgnoreCase) && PaidDate is null)
        {
            yield return new ValidationResult(
                "PaidDate is required when Status is Paid.",
                new[] { nameof(PaidDate), nameof(Status) });
        }

        if (PaidDate.HasValue && PaidDate.Value.Date < BillDate.Date)
        {
            yield return new ValidationResult(
                "PaidDate cannot be earlier than BillDate.",
                new[] { nameof(PaidDate), nameof(BillDate) });
        }
    }
}
