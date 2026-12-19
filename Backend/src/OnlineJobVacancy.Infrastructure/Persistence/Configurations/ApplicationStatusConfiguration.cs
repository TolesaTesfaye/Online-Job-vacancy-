using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineJobVacancy.Domain.Entities;
using OnlineJobVacancy.Domain.Enums;

namespace OnlineJobVacancy.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for ApplicationStatus entity
/// </summary>
public class ApplicationStatusConfiguration : IEntityTypeConfiguration<ApplicationStatus>
{
    public void Configure(EntityTypeBuilder<ApplicationStatus> builder)
    {
        // Primary key
        builder.HasKey(a => a.Id);

        // Required properties
        builder.Property(a => a.Status).IsRequired().HasMaxLength(50);

        // Seed reference data aligned with SRS US-06 & US-11
        builder.HasData(
            new ApplicationStatus { Id = (int)ApplicationStatusEnum.Submitted, Status = "Submitted" },
            new ApplicationStatus { Id = (int)ApplicationStatusEnum.UnderReview, Status = "Under Review" },
            new ApplicationStatus { Id = (int)ApplicationStatusEnum.Shortlisted, Status = "Shortlisted" },
            new ApplicationStatus { Id = (int)ApplicationStatusEnum.Rejected, Status = "Rejected" },
            new ApplicationStatus { Id = (int)ApplicationStatusEnum.Accepted, Status = "Accepted" },
            new ApplicationStatus { Id = (int)ApplicationStatusEnum.Withdrawn, Status = "Withdrawn" }
        );

        // Table name
        builder.ToTable("ApplicationStatuses");
    }
}
