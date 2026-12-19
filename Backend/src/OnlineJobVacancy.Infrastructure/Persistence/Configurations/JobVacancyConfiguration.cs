using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineJobVacancy.Domain.Entities;

namespace OnlineJobVacancy.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for JobVacancy entity
/// </summary>
public class JobVacancyConfiguration : IEntityTypeConfiguration<JobVacancy>
{
    public void Configure(EntityTypeBuilder<JobVacancy> builder)
    {
        // Primary key
        builder.HasKey(jv => jv.Id);

        // Required properties
        builder.Property(jv => jv.CompanyId).IsRequired();
        builder.Property(jv => jv.CategoryId).IsRequired();
        builder.Property(jv => jv.LocationId).IsRequired();
        builder.Property(jv => jv.Title).IsRequired().HasMaxLength(500);
        builder.Property(jv => jv.Description).IsRequired().HasMaxLength(5000);
        builder.Property(jv => jv.JobType).IsRequired();
        builder.Property(jv => jv.ExperienceLevel).IsRequired();
        builder.Property(jv => jv.PostedDate).IsRequired();
        builder.Property(jv => jv.DeadlineDate).IsRequired();
        builder.Property(jv => jv.CreatedAt).IsRequired();
        builder.Property(jv => jv.UpdatedAt).IsRequired();
        builder.Property(jv => jv.IsActive).IsRequired().HasDefaultValue(true);

        // Optional properties
        builder.Property(jv => jv.Requirements).HasMaxLength(2000);
        builder.Property(jv => jv.Benefits).HasMaxLength(2000);
        builder.Property(jv => jv.SalaryMin).HasColumnType("decimal(18,2)");
        builder.Property(jv => jv.SalaryMax).HasColumnType("decimal(18,2)");
        builder.Property(jv => jv.SalaryCurrency).HasMaxLength(10);

        // Indexes for better query performance
        builder.HasIndex(jv => new { jv.CompanyId, jv.IsActive });
        builder.HasIndex(jv => new { jv.CategoryId, jv.IsActive });
        builder.HasIndex(jv => new { jv.LocationId, jv.IsActive });
        builder.HasIndex(jv => jv.DeadlineDate);

        // Relationships
        builder.HasOne(jv => jv.Company)
            .WithMany(c => c.JobVacancies)
            .HasForeignKey(jv => jv.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(jv => jv.Category)
            .WithMany(c => c.JobVacancies)
            .HasForeignKey(jv => jv.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(jv => jv.Location)
            .WithMany(l => l.JobVacancies)
            .HasForeignKey(jv => jv.LocationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Table name
        builder.ToTable("JobVacancies");
    }
}
