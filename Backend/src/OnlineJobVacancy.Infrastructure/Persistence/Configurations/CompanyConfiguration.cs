using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineJobVacancy.Domain.Entities;

namespace OnlineJobVacancy.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for Company entity
/// </summary>
public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        // Primary key
        builder.HasKey(c => c.Id);

        // Unique constraints
        builder.HasIndex(c => c.Name).IsUnique();

        // Required properties
        builder.Property(c => c.Name).IsRequired().HasMaxLength(256);
        builder.Property(c => c.Email).IsRequired().HasMaxLength(256);
        builder.Property(c => c.CreatedAt).IsRequired();
        builder.Property(c => c.UpdatedAt).IsRequired();
        builder.Property(c => c.IsVerified).IsRequired().HasDefaultValue(false);
        builder.Property(c => c.IsActive).IsRequired().HasDefaultValue(true);

        // Optional properties
        builder.Property(c => c.PhoneNumber).HasMaxLength(20);
        builder.Property(c => c.Website).HasMaxLength(500);
        builder.Property(c => c.Description).HasMaxLength(2000);
        builder.Property(c => c.LogoUrl).HasMaxLength(500);
        builder.Property(c => c.Industry).HasMaxLength(100);
        builder.Property(c => c.HeadquartersLocation).HasMaxLength(500);

        // Relationships
        builder.HasMany(c => c.JobVacancies)
            .WithOne(jv => jv.Company)
            .HasForeignKey(jv => jv.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        // Table name
        builder.ToTable("Companies");
    }
}
