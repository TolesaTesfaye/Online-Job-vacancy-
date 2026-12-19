using System.ComponentModel.DataAnnotations;

namespace OnlineJobVacancy.Domain.Entities;

/// <summary>
/// Represents a company (employer)
/// </summary>
public class Company
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [StringLength(256)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    [StringLength(500)]
    public string? Website { get; set; }

    [StringLength(2000)]
    public string? Description { get; set; }

    [StringLength(500)]
    public string? LogoUrl { get; set; }

    [StringLength(100)]
    public string? Industry { get; set; }

    public int EmployeeCount { get; set; }

    [StringLength(500)]
    public string? HeadquartersLocation { get; set; }

    public DateTime? FoundedDate { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public bool IsVerified { get; set; } = false;

    [Required]
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ICollection<JobVacancy> JobVacancies { get; set; } = new List<JobVacancy>();
    public ICollection<User> Employees { get; set; } = new List<User>();
}
