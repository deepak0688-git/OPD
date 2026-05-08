namespace OPD.Infrastructure.Repositories.Models;

/// <summary>
/// Represents patient data with role-based clinical notes visibility.
/// </summary>
public class PatientSecureView
{
    /// <summary>
    /// Gets or sets patient identifier.
    /// </summary>
    public int PatientId { get; set; }

    /// <summary>
    /// Gets or sets patient name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets patient mobile number.
    /// </summary>
    public string Mobile { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets patient email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets patient city.
    /// </summary>
    public string City { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets doctor identifier assigned to this patient.
    /// </summary>
    public int DoctorId { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether clinical notes can be viewed.
    /// </summary>
    public bool CanViewClinicalNotes { get; set; }

    /// <summary>
    /// Gets or sets consultation notes if caller is authorized.
    /// </summary>
    public string? ClinicalConsultationNotes { get; set; }
}
