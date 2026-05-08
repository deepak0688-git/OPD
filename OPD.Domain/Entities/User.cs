namespace OPD.Domain.Entities;

/// <summary>
/// Represents an application user in the OPD management system.
/// </summary>
public class User
{
    /// <summary>
    /// Gets or sets the unique user identifier.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Gets or sets the user's first name.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user's last name.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user's email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user's password.
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user type.
    /// </summary>
    public string UserType { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets patients managed by this user.
    /// </summary>
    public ICollection<Patient> Patients { get; set; } = new List<Patient>();

    /// <summary>
    /// Gets or sets doctor profiles linked to this user account.
    /// </summary>
    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
}
