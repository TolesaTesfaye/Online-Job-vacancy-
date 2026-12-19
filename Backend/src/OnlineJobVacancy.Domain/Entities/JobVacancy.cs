using OnlineJobVacancy.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineJobVacancy.Domain.Entities;

/// <summary>
/// Represents a job vacancy posted by a company
/// </summary>
public class JobVacancy
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid CompanyId { get; set; }

    [Required]
    public Guid CategoryId { get; set; }

    [Required]
    public Guid LocationId { get; set; }

    [Required]
    [StringLength(500)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(5000)]
    public string Description { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Requirements { get; set; }

    [StringLength(2000)]
    public string? Benefits { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? SalaryMin { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? SalaryMax { get; set; }

    [StringLength(10)]
    public string SalaryCurrency { get; set; } = "USD";

    [Required]
    public JobType JobType { get; set; }

    [Required]
    public ExperienceLevel ExperienceLevel { get; set; }

    public int NumberOfPositions { get; set; } = 1;

    [Required]
    public DateTime PostedDate { get; set; } = DateTime.UtcNow;

    [Required]
    public DateTime DeadlineDate { get; set; }

    public int ViewCount { get; set; } = 0;

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public bool IsActive { get; set; } = true;

    // Foreign key navigation properties
    [ForeignKey(nameof(CompanyId))]
    public Company Company { get; set; } = null!;

    [ForeignKey(nameof(CategoryId))]
    public Category Category { get; set; } = null!;

    [ForeignKey(nameof(LocationId))]
    public Location Location { get; set; } = null!;

    // Collection navigation properties
    public ICollection<Application> Applications { get; set; } = new List<Application>();
    public ICollection<JobVacancySkill> RequiredSkills { get; set; } = new List<JobVacancySkill>();
}
