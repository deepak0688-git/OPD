using System.ComponentModel.DataAnnotations;

namespace OPD.UI.Models;

/// <summary>
/// Represents billing data used by the UI for CRUD operations.
/// </summary>
public sealed class BillingModel : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "Bill Id must be greater than 0.")]
    public int BillId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a patient.")]
    public int PatientId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a doctor.")]
    public int DoctorId { get; set; }

    [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "Bill amount must be between 0.01 and 99999999.99.")]
    public decimal BillAmount { get; set; }

    [Range(typeof(decimal), "0.00", "99999999.99", ErrorMessage = "Doctor share must be between 0.00 and 99999999.99.")]
    public decimal DoctorShare { get; set; }

    [Required(ErrorMessage = "Status is required.")]
    [StringLength(20, MinimumLength = 3, ErrorMessage = "Status must be between 3 and 20 characters.")]
    public string Status { get; set; } = "Pending";

    [Required(ErrorMessage = "Bill date is required.")]
    public DateTime BillDate { get; set; }

    public DateTime? PaidDate { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Status.Equals("Paid", StringComparison.OrdinalIgnoreCase) && PaidDate is null)
        {
            yield return new ValidationResult(
                "Paid date is required when the bill status is Paid.",
                new[] { nameof(PaidDate), nameof(Status) });
        }
    }
}
