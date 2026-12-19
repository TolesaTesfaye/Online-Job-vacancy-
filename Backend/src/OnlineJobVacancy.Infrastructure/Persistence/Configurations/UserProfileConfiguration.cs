using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineJobVacancy.Domain.Entities;

namespace OnlineJobVacancy.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for UserProfile entity
/// </summary>
public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        // Primary key
        builder.HasKey(up => up.Id);

        // Unique constraints
        builder.HasIndex(up => up.UserId).IsUnique();

        // Required properties
        builder.Property(up => up.UserId).IsRequired();
        builder.Property(up => up.CreatedAt).IsRequired();
        builder.Property(up => up.UpdatedAt).IsRequired();

        // Optional properties
        builder.Property(up => up.Bio).HasMaxLength(1000);
        builder.Property(up => up.Website).HasMaxLength(500);
        builder.Property(up => up.Address).HasMaxLength(500);
        builder.Property(up => up.City).HasMaxLength(100);
        builder.Property(up => up.Country).HasMaxLength(100);
        builder.Property(up => up.CurrentJobTitle).HasMaxLength(200);

        // Relationship
        builder.HasOne(up => up.User)
            .WithOne(u => u.UserProfile)
            .HasForeignKey<UserProfile>(up => up.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Table name
        builder.ToTable("UserProfiles");
    }
}
