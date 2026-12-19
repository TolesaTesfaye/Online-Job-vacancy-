using System.ComponentModel.DataAnnotations;

namespace OnlineJobVacancy.Domain.Entities;

/// <summary>
/// Represents application status values (reference data)
/// </summary>
public class ApplicationStatus
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Status { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<Application> Applications { get; set; } = new List<Application>();
}
