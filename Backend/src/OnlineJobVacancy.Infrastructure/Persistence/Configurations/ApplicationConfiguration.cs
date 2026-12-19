using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DomainApplication = OnlineJobVacancy.Domain.Entities.Application;

namespace OnlineJobVacancy.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for Application entity
/// </summary>
public class ApplicationConfiguration : IEntityTypeConfiguration<DomainApplication>
{
    public void Configure(EntityTypeBuilder<DomainApplication> builder)
    {
        // Primary key
        builder.HasKey(a => a.Id);

        // Required properties
        builder.Property(a => a.UserId).IsRequired();
        builder.Property(a => a.JobVacancyId).IsRequired();
        builder.Property(a => a.ApplicationStatusId).IsRequired();
        builder.Property(a => a.ResumeId).IsRequired();
        builder.Property(a => a.AppliedDate).IsRequired();
        builder.Property(a => a.UpdatedDate).IsRequired();

        // Optional properties
        builder.Property(a => a.CoverLetter).HasMaxLength(2000);
        builder.Property(a => a.RejectionReason).HasMaxLength(500);
        builder.Property(a => a.Rating).IsRequired(false);

        // Unique constraint to prevent duplicate applications (SRS US-10 AC-2)
        builder.HasIndex(a => new { a.UserId, a.JobVacancyId }).IsUnique();

        // Indexes for better query performance
        builder.HasIndex(a => new { a.UserId, a.AppliedDate });
        builder.HasIndex(a => new { a.JobVacancyId, a.ApplicationStatusId });
        builder.HasIndex(a => a.ApplicationStatusId);

        // Relationships
        builder.HasOne(a => a.User)
            .WithMany(u => u.Applications)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.JobVacancy)
            .WithMany(jv => jv.Applications)
            .HasForeignKey(a => a.JobVacancyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.ApplicationStatus)
            .WithMany(s => s.Applications)
            .HasForeignKey(a => a.ApplicationStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Resume)
            .WithMany(r => r.Applications)
            .HasForeignKey(a => a.ResumeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Table name
        builder.ToTable("Applications");
    }
}
