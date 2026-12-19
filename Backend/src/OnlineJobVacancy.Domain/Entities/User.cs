using OnlineJobVacancy.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace OnlineJobVacancy.Domain.Entities;

/// <summary>
/// Represents a user (job seeker or employer)
/// </summary>
public class User
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    [StringLength(500)]
    public string? ProfileImageUrl { get; set; }

    [Required]
    public UserRole UserRole { get; set; } = UserRole.JobSeeker;

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public UserProfile? UserProfile { get; set; }
    public ICollection<Resume> Resumes { get; set; } = new List<Resume>();
    public ICollection<Application> Applications { get; set; } = new List<Application>();
    public ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();

    // For employers: navigation to their company
    public Guid? CompanyId { get; set; }
    public Company? Company { get; set; }
}
