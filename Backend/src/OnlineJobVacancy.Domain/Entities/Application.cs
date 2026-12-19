using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineJobVacancy.Domain.Entities;

/// <summary>
/// Represents a job application from a user
/// </summary>
public class Application
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid UserId { get; set; }

    [Required]
    public Guid JobVacancyId { get; set; }

    [Required]
    public int ApplicationStatusId { get; set; }

    [Required]
    public Guid ResumeId { get; set; }

    [StringLength(2000)]
    public string? CoverLetter { get; set; }

    [Required]
    public DateTime AppliedDate { get; set; } = DateTime.UtcNow;

    [Required]
    public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;

    [StringLength(500)]
    public string? RejectionReason { get; set; }

    [Range(1, 5)]
    public int? Rating { get; set; }

    // Foreign key navigation properties
    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;

    [ForeignKey(nameof(JobVacancyId))]
    public JobVacancy JobVacancy { get; set; } = null!;

    [ForeignKey(nameof(ApplicationStatusId))]
    public ApplicationStatus ApplicationStatus { get; set; } = null!;

    [ForeignKey(nameof(ResumeId))]
    public Resume Resume { get; set; } = null!;
}
