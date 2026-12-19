namespace OnlineJobVacancy.Domain.Enums;

/// <summary>
/// Defines the status of a job application (aligned with SRS US-06 and US-11).
/// </summary>
public enum ApplicationStatusEnum
{
    Submitted = 1,
    UnderReview = 2,
    Shortlisted = 3,
    Rejected = 4,
    Accepted = 5,
    Withdrawn = 6
}
