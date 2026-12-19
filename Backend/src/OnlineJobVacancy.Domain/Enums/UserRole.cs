namespace OnlineJobVacancy.Domain.Enums;

/// <summary>
/// Defines the role/type of user in the system
/// </summary>
public enum UserRole
{
    /// <summary>
    /// User searching for jobs
    /// </summary>
    JobSeeker = 0,

    /// <summary>
    /// Company representative posting jobs
    /// </summary>
    Employer = 1,

    /// <summary>
    /// System administrator
    /// </summary>
    Admin = 2
}
