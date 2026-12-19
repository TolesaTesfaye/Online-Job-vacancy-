using System.ComponentModel.DataAnnotations;
using OnlineJobVacancy.Domain.Enums;

namespace OnlineJobVacancy.Application.DTOs;

public class LookupItemDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class JobTypeItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class JobSummaryDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public Guid CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public Guid LocationId { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public string JobType { get; set; } = string.Empty;
    public string ExperienceLevel { get; set; } = string.Empty;
    public int NumberOfPositions { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public string SalaryCurrency { get; set; } = "USD";
    public DateTime PostedDate { get; set; }
    public DateTime DeadlineDate { get; set; }
    public bool IsActive { get; set; }
    public bool IsExpired => DeadlineDate < DateTime.UtcNow;
    public int ApplicantCount { get; set; }
}

public class JobDetailDto : JobSummaryDto
{
    public string Description { get; set; } = string.Empty;
    public string? Requirements { get; set; }
    public string? Benefits { get; set; }
    public string? CompanyDescription { get; set; }
    public string? CompanyWebsite { get; set; }
    public string? CompanyIndustry { get; set; }
    public int ViewCount { get; set; }
}

public class CreateOrUpdateJobRequest
{
    [Required, StringLength(500)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(5000)]
    public string Description { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Requirements { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Benefits { get; set; }

    [Required]
    public Guid CategoryId { get; set; }

    [Required]
    public Guid LocationId { get; set; }

    [Required]
    public JobType JobType { get; set; }

    public ExperienceLevel ExperienceLevel { get; set; } = ExperienceLevel.Entry;

    [Range(1, 500)]
    public int NumberOfPositions { get; set; } = 1;

    [Range(0, double.MaxValue)]
    public decimal? SalaryMin { get; set; }

    [Range(0, double.MaxValue)]
    public decimal? SalaryMax { get; set; }

    [StringLength(10)]
    public string SalaryCurrency { get; set; } = "USD";

    [Required]
    public DateTime DeadlineDate { get; set; }
}

public class JobQueryParams
{
    public string? Q { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? LocationId { get; set; }
    public JobType? JobType { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}
