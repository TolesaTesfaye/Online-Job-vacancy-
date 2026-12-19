using System.ComponentModel.DataAnnotations;

namespace OnlineJobVacancy.Domain.Entities;

/// <summary>
/// Represents a skill (technical, soft, etc.)
/// </summary>
public class Skill
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Category { get; set; }

    [Required]
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();
    public ICollection<JobVacancySkill> JobVacancySkills { get; set; } = new List<JobVacancySkill>();
}
