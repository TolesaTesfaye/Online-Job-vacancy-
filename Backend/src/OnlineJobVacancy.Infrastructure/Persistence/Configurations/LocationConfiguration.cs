using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineJobVacancy.Domain.Entities;

namespace OnlineJobVacancy.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for Location entity
/// </summary>
public class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        // Primary key
        builder.HasKey(l => l.Id);

        // Required properties
        builder.Property(l => l.City).IsRequired().HasMaxLength(100);
        builder.Property(l => l.Country).IsRequired().HasMaxLength(100);
        builder.Property(l => l.IsActive).IsRequired().HasDefaultValue(true);

        // Optional properties
        builder.Property(l => l.State).HasMaxLength(100);
        builder.Property(l => l.PostalCode).HasMaxLength(20);

        // Table name
        builder.ToTable("Locations");
    }
}
