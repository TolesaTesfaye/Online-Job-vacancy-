using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OnlineJobVacancy.Domain.Entities;
using OnlineJobVacancy.Domain.Enums;

namespace OnlineJobVacancy.Infrastructure.Persistence;

/// <summary>
/// Idempotently seeds lookup data (Categories, Locations, ApplicationStatuses) and a default Admin account.
/// </summary>
public static class DatabaseSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db, IConfiguration config, ILogger logger)
    {
        try
        {
            // Automatically create database and apply EF Core migrations on startup
            try
            {
                await db.Database.MigrateAsync();
            }
            catch (Exception migEx)
            {
                logger.LogWarning(migEx, "MigrateAsync failed, falling back to EnsureCreatedAsync.");
                await db.Database.EnsureCreatedAsync();
            }

            var shortlisted = await db.ApplicationStatuses.FirstOrDefaultAsync(s => s.Id == (int)ApplicationStatusEnum.Shortlisted);
            if (shortlisted is not null && shortlisted.Status != "Shortlisted")
            {
                shortlisted.Status = "Shortlisted";
                await db.SaveChangesAsync();
            }

            // Ensure unique index on (UserId, JobVacancyId) exists for US-10 AC-2
            await db.Database.ExecuteSqlRawAsync(@"
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Applications_UserId_JobVacancyId' AND object_id = OBJECT_ID('Applications'))
                BEGIN
                    CREATE UNIQUE INDEX IX_Applications_UserId_JobVacancyId ON Applications (UserId, JobVacancyId);
                END");

            // Ensure Notifications table exists even on already-created databases
            await db.Database.ExecuteSqlRawAsync(@"
                IF OBJECT_ID('dbo.Notifications', 'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Notifications (
                        Id uniqueidentifier NOT NULL PRIMARY KEY,
                        UserId uniqueidentifier NOT NULL,
                        Title nvarchar(200) NOT NULL,
                        Message nvarchar(1000) NOT NULL,
                        Type nvarchar(50) NOT NULL,
                        Link nvarchar(200) NULL,
                        IsRead bit NOT NULL DEFAULT 0,
                        CreatedAt datetime2 NOT NULL,
                        CONSTRAINT FK_Notifications_Users_UserId FOREIGN KEY (UserId) REFERENCES dbo.Users(Id) ON DELETE CASCADE
                    );
                    CREATE INDEX IX_Notifications_UserId_IsRead_CreatedAt ON dbo.Notifications (UserId, IsRead, CreatedAt);
                END");

            if (!await db.ApplicationStatuses.AnyAsync())
            {
                db.ApplicationStatuses.AddRange(
                    new ApplicationStatus { Id = (int)ApplicationStatusEnum.Submitted, Status = "Submitted" },
                    new ApplicationStatus { Id = (int)ApplicationStatusEnum.UnderReview, Status = "Under Review" },
                    new ApplicationStatus { Id = (int)ApplicationStatusEnum.Shortlisted, Status = "Shortlisted" },
                    new ApplicationStatus { Id = (int)ApplicationStatusEnum.Rejected, Status = "Rejected" },
                    new ApplicationStatus { Id = (int)ApplicationStatusEnum.Accepted, Status = "Accepted" },
                    new ApplicationStatus { Id = (int)ApplicationStatusEnum.Withdrawn, Status = "Withdrawn" }
                );
                await db.SaveChangesAsync();
            }

            if (!await db.Categories.AnyAsync())
            {
                db.Categories.AddRange(
                    new Category { Id = Guid.NewGuid(), Name = "Technology", Description = "Software engineering, IT, and cloud roles" },
                    new Category { Id = Guid.NewGuid(), Name = "Design & Creative", Description = "UI/UX, product design, and media" },
                    new Category { Id = Guid.NewGuid(), Name = "Sales & Marketing", Description = "Marketing, growth, and business development" },
                    new Category { Id = Guid.NewGuid(), Name = "Finance", Description = "Accounting, analysis, and banking" },
                    new Category { Id = Guid.NewGuid(), Name = "Healthcare", Description = "Medical, clinical, and public health roles" },
                    new Category { Id = Guid.NewGuid(), Name = "Operations", Description = "Logistics, HR, and administration" }
                );
                await db.SaveChangesAsync();
            }

            if (!await db.Locations.AnyAsync())
            {
                db.Locations.AddRange(
                    new Location { Id = Guid.NewGuid(), City = "Addis Ababa", Country = "Ethiopia" },
                    new Location { Id = Guid.NewGuid(), City = "Harar", Country = "Ethiopia" },
                    new Location { Id = Guid.NewGuid(), City = "Dire Dawa", Country = "Ethiopia" },
                    new Location { Id = Guid.NewGuid(), City = "Adama", Country = "Ethiopia" },
                    new Location { Id = Guid.NewGuid(), City = "Remote", Country = "Global" }
                );
                await db.SaveChangesAsync();
            }

            var adminEmail = (config["SeedAdmin:Email"] ?? "admin@jobconnect.com").Trim().ToLowerInvariant();
            if (!await db.Users.AnyAsync(u => u.Email.ToLower() == adminEmail))
            {
                var adminPassword = config["SeedAdmin:Password"] ?? "Admin@12345";
                var hasher = new PasswordHasher<User>();
                var now = DateTime.UtcNow;
                var admin = new User
                {
                    Id = Guid.NewGuid(),
                    Email = adminEmail,
                    FirstName = "System",
                    LastName = "Administrator",
                    UserRole = UserRole.Admin,
                    IsActive = true,
                    CreatedAt = now,
                    UpdatedAt = now
                };
                admin.PasswordHash = hasher.HashPassword(admin, adminPassword);
                db.Users.Add(admin);
                await db.SaveChangesAsync();
                logger.LogInformation("Seeded default admin account: {Email}", adminEmail);
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Database seeding skipped (ensure SQL Server is running and migrations are applied).");
        }
    }
}
