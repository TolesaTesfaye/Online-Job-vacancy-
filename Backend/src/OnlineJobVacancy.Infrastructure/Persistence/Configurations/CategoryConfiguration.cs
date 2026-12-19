using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineJobVacancy.Domain.Entities;

namespace OnlineJobVacancy.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for Category entity
/// </summary>
public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        // Primary key
        builder.HasKey(c => c.Id);

        // Unique constraints
        builder.HasIndex(c => c.Name).IsUnique();

        // Required properties
        builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
        builder.Property(c => c.IsActive).IsRequired().HasDefaultValue(true);

        // Optional properties
        builder.Property(c => c.Description).HasMaxLength(500);
        builder.Property(c => c.IconUrl).HasMaxLength(500);

        // Table name
        builder.ToTable("Categories");
    }
}
