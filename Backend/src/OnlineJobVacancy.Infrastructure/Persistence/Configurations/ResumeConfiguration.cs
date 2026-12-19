using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineJobVacancy.Domain.Entities;

namespace OnlineJobVacancy.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for Resume entity
/// </summary>
public class ResumeConfiguration : IEntityTypeConfiguration<Resume>
{
    public void Configure(EntityTypeBuilder<Resume> builder)
    {
        // Primary key
        builder.HasKey(r => r.Id);

        // Required properties
        builder.Property(r => r.UserId).IsRequired();
        builder.Property(r => r.FileName).IsRequired().HasMaxLength(500);
        builder.Property(r => r.FileUrl).IsRequired().HasMaxLength(1000);
        builder.Property(r => r.UploadedDate).IsRequired();
        builder.Property(r => r.UpdatedDate).IsRequired();
        builder.Property(r => r.IsActive).IsRequired().HasDefaultValue(true);

        // Index for user lookups
        builder.HasIndex(r => new { r.UserId, r.IsActive });

        // Relationship
        builder.HasOne(r => r.User)
            .WithMany(u => u.Resumes)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Table name
        builder.ToTable("Resumes");
    }
}
