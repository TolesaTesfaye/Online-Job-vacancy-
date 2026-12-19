using OnlineJobVacancy.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineJobVacancy.Domain.Entities;

/// <summary>
/// Junction entity for many-to-many relationship between JobVacancy and Skill
/// </summary>
public class JobVacancySkill
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid JobVacancyId { get; set; }

    [Required]
    public Guid SkillId { get; set; }

    public bool IsRequired { get; set; } = true;

    [Required]
    public ProficiencyLevel ProficiencyLevel { get; set; }

    // Foreign key navigation properties
    [ForeignKey(nameof(JobVacancyId))]
    public JobVacancy JobVacancy { get; set; } = null!;

    [ForeignKey(nameof(SkillId))]
    public Skill Skill { get; set; } = null!;
}
