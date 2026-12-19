using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineJobVacancy.Domain.Entities;

/// <summary>
/// Represents a resume/CV uploaded by a user
/// </summary>
public class Resume
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid UserId { get; set; }

    [Required]
    [StringLength(500)]
    public string FileName { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string FileUrl { get; set; } = string.Empty;

    public bool IsPrimary { get; set; } = false;

    [Required]
    public DateTime UploadedDate { get; set; } = DateTime.UtcNow;

    [Required]
    public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;

    [Required]
    public bool IsActive { get; set; } = true;

    // Foreign key navigation property
    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;

    // Reverse navigation
    public ICollection<Application> Applications { get; set; } = new List<Application>();
}
