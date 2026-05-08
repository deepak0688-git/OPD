namespace OPD.Domain.Constants;

/// <summary>
/// Canonical user-type names used across the OPD application.
/// </summary>
public static class UserTypes
{
    public const string Admin = "Admin";
    public const string Doctor = "Doctor";
    public const string Staff = "Staff";
    public const string Receptionist = "Receptionist";

    public const string AllowedPattern = "^(Admin|Doctor|Staff|Receptionist)$";
}
