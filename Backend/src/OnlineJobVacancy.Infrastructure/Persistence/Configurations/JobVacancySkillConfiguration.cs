using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineJobVacancy.Domain.Entities;

namespace OnlineJobVacancy.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for JobVacancySkill junction entity
/// </summary>
public class JobVacancySkillConfiguration : IEntityTypeConfiguration<JobVacancySkill>
{
    public void Configure(EntityTypeBuilder<JobVacancySkill> builder)
    {
        // Primary key
        builder.HasKey(js => js.Id);

        // Required properties
        builder.Property(js => js.JobVacancyId).IsRequired();
        builder.Property(js => js.SkillId).IsRequired();
        builder.Property(js => js.IsRequired).IsRequired();
        builder.Property(js => js.ProficiencyLevel).IsRequired();

        // Composite unique index to prevent duplicates
        builder.HasIndex(js => new { js.JobVacancyId, js.SkillId }).IsUnique();

        // Relationships
        builder.HasOne(js => js.JobVacancy)
            .WithMany(jv => jv.RequiredSkills)
            .HasForeignKey(js => js.JobVacancyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(js => js.Skill)
            .WithMany(s => s.JobVacancySkills)
            .HasForeignKey(js => js.SkillId)
            .OnDelete(DeleteBehavior.Cascade);

        // Table name
        builder.ToTable("JobVacancySkills");
    }
}
