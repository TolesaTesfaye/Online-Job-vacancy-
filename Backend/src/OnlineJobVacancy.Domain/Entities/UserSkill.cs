using OnlineJobVacancy.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineJobVacancy.Domain.Entities;

/// <summary>
/// Junction entity for many-to-many relationship between User and Skill
/// </summary>
public class UserSkill
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid UserId { get; set; }

    [Required]
    public Guid SkillId { get; set; }

    [Required]
    public ProficiencyLevel ProficiencyLevel { get; set; }

    public int? YearsOfExperience { get; set; }

    // Foreign key navigation properties
    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;

    [ForeignKey(nameof(SkillId))]
    public Skill Skill { get; set; } = null!;
}
