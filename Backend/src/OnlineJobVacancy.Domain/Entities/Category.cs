using System.ComponentModel.DataAnnotations;

namespace OnlineJobVacancy.Domain.Entities;

/// <summary>
/// Represents a job category
/// </summary>
public class Category
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(500)]
    public string? IconUrl { get; set; }

    [Required]
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ICollection<JobVacancy> JobVacancies { get; set; } = new List<JobVacancy>();
}
