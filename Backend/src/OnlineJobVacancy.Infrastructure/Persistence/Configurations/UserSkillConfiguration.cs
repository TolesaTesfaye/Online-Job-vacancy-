using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineJobVacancy.Domain.Entities;

namespace OnlineJobVacancy.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for UserSkill junction entity
/// </summary>
public class UserSkillConfiguration : IEntityTypeConfiguration<UserSkill>
{
    public void Configure(EntityTypeBuilder<UserSkill> builder)
    {
        // Primary key
        builder.HasKey(us => us.Id);

        // Required properties
        builder.Property(us => us.UserId).IsRequired();
        builder.Property(us => us.SkillId).IsRequired();
        builder.Property(us => us.ProficiencyLevel).IsRequired();

        // Composite unique index to prevent duplicates
        builder.HasIndex(us => new { us.UserId, us.SkillId }).IsUnique();

        // Relationships
        builder.HasOne(us => us.User)
            .WithMany(u => u.UserSkills)
            .HasForeignKey(us => us.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(us => us.Skill)
            .WithMany(s => s.UserSkills)
            .HasForeignKey(us => us.SkillId)
            .OnDelete(DeleteBehavior.Cascade);

        // Table name
        builder.ToTable("UserSkills");
    }
}
