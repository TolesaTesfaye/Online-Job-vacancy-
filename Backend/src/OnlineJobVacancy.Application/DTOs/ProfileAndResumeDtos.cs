using System.ComponentModel.DataAnnotations;

namespace OnlineJobVacancy.Application.DTOs;

public class SeekerProfileDto
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Bio { get; set; }
    public string? Website { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public int YearsOfExperience { get; set; }
    public string? CurrentJobTitle { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class UpdateSeekerProfileRequest
{
    [Required, StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    [StringLength(1000)]
    public string? Bio { get; set; }

    [StringLength(500)]
    public string? Website { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }

    [StringLength(100)]
    public string? City { get; set; }

    [StringLength(100)]
    public string? Country { get; set; }

    [Range(0, 60)]
    public int YearsOfExperience { get; set; }

    [StringLength(200)]
    public string? CurrentJobTitle { get; set; }
}

public class EmployerProfileDto
{
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Website { get; set; }
    public string? Description { get; set; }
    public string? LogoUrl { get; set; }
    public string? Industry { get; set; }
    public int EmployeeCount { get; set; }
    public string? HeadquartersLocation { get; set; }
    public DateTime? FoundedDate { get; set; }
    public bool IsVerified { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class UpdateEmployerProfileRequest
{
    [Required, StringLength(256)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    [StringLength(500)]
    public string? Website { get; set; }

    [StringLength(2000)]
    public string? Description { get; set; }

    [StringLength(100)]
    public string? Industry { get; set; }

    [Range(0, 1000000)]
    public int EmployeeCount { get; set; }

    [StringLength(500)]
    public string? HeadquartersLocation { get; set; }

    public DateTime? FoundedDate { get; set; }
}

public class ResumeDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
    public DateTime UploadedDate { get; set; }
    public DateTime UpdatedDate { get; set; }
    public string DownloadUrl { get; set; } = string.Empty;
}
