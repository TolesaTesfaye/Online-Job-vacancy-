using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineJobVacancy.Domain.Entities;

namespace OnlineJobVacancy.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for Skill entity
/// </summary>
public class SkillConfiguration : IEntityTypeConfiguration<Skill>
{
    public void Configure(EntityTypeBuilder<Skill> builder)
    {
        // Primary key
        builder.HasKey(s => s.Id);

        // Unique constraints
        builder.HasIndex(s => s.Name).IsUnique();

        // Required properties
        builder.Property(s => s.Name).IsRequired().HasMaxLength(100);
        builder.Property(s => s.IsActive).IsRequired().HasDefaultValue(true);

        // Optional properties
        builder.Property(s => s.Category).HasMaxLength(100);

        // Table name
        builder.ToTable("Skills");
    }
}
