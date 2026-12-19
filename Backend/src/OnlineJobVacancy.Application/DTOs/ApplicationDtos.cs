using System.ComponentModel.DataAnnotations;
using OnlineJobVacancy.Domain.Enums;

namespace OnlineJobVacancy.Application.DTOs;

public class ApplyForJobRequest
{
    [Required]
    public Guid ResumeId { get; set; }

    [StringLength(2000)]
    public string? CoverLetter { get; set; }
}

public class UpdateApplicationStatusRequest
{
    [Required]
    public ApplicationStatusEnum Status { get; set; }

    [StringLength(500)]
    public string? RejectionReason { get; set; }

    [Range(1, 5)]
    public int? Rating { get; set; }
}

public class ApplicationSummaryDto
{
    public Guid Id { get; set; }
    public Guid JobVacancyId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string LocationName { get; set; } = string.Empty;
    public Guid ApplicantId { get; set; }
    public string ApplicantName { get; set; } = string.Empty;
    public string ApplicantEmail { get; set; } = string.Empty;
    public int StatusId { get; set; }
    public string Status { get; set; } = string.Empty;
    public Guid ResumeId { get; set; }
    public string ResumeFileName { get; set; } = string.Empty;
    public string ResumeDownloadUrl { get; set; } = string.Empty;
    public DateTime AppliedDate { get; set; }
    public DateTime UpdatedDate { get; set; }
}

public class ApplicationDetailDto : ApplicationSummaryDto
{
    public string? CoverLetter { get; set; }
    public string? RejectionReason { get; set; }
    public int? Rating { get; set; }
    public string? ApplicantPhone { get; set; }
    public string? ApplicantBio { get; set; }
    public string? ApplicantJobTitle { get; set; }
    public int ApplicantYearsOfExperience { get; set; }
    public string? ApplicantCity { get; set; }
    public string? ApplicantCountry { get; set; }
}

public class AdminUserDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}".Trim();
    public string? PhoneNumber { get; set; }
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string? CompanyName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int ApplicationsCount { get; set; }
    public int ResumesCount { get; set; }
}

public class UpdateUserStatusRequest
{
    public bool IsActive { get; set; }
}

public class AdminDashboardDto
{
    public int TotalUsers { get; set; }
    public int TotalEmployers { get; set; }
    public int TotalJobSeekers { get; set; }
    public int TotalVacancies { get; set; }
    public int ActiveVacancies { get; set; }
    public int TotalApplications { get; set; }
    public int ShortlistedApplications { get; set; }
}
