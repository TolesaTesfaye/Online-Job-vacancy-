using Microsoft.EntityFrameworkCore;
using OnlineJobVacancy.Application.DTOs;
using OnlineJobVacancy.Application.Interfaces;
using OnlineJobVacancy.Domain.Entities;
using OnlineJobVacancy.Domain.Exceptions;
using OnlineJobVacancy.Infrastructure.Persistence;

namespace OnlineJobVacancy.Infrastructure.Services;

public class ProfileService : IProfileService
{
    private readonly ApplicationDbContext _db;

    public ProfileService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<SeekerProfileDto> GetSeekerProfileAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _db.Users
            .AsNoTracking()
            .Include(u => u.UserProfile)
            .FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw new NotFoundException("User account not found.");

        return MapSeeker(user, user.UserProfile);
    }

    public async Task<SeekerProfileDto> UpdateSeekerProfileAsync(Guid userId, UpdateSeekerProfileRequest request, CancellationToken ct = default)
    {
        var user = await _db.Users
            .Include(u => u.UserProfile)
            .FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw new NotFoundException("User account not found.");

        var now = DateTime.UtcNow;
        user.FirstName = request.FirstName.Trim();
        user.LastName = request.LastName.Trim();
        user.PhoneNumber = request.PhoneNumber?.Trim();
        user.UpdatedAt = now;

        if (user.UserProfile is null)
        {
            user.UserProfile = new UserProfile
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                CreatedAt = now
            };
            _db.UserProfiles.Add(user.UserProfile);
        }

        user.UserProfile.Bio = request.Bio?.Trim();
        user.UserProfile.Website = request.Website?.Trim();
        user.UserProfile.Address = request.Address?.Trim();
        user.UserProfile.City = request.City?.Trim();
        user.UserProfile.Country = request.Country?.Trim();
        user.UserProfile.YearsOfExperience = request.YearsOfExperience;
        user.UserProfile.CurrentJobTitle = request.CurrentJobTitle?.Trim();
        user.UserProfile.UpdatedAt = now;

        await _db.SaveChangesAsync(ct);
        return MapSeeker(user, user.UserProfile);
    }

    public async Task<EmployerProfileDto> GetEmployerProfileAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _db.Users
            .AsNoTracking()
            .Include(u => u.Company)
            .FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw new NotFoundException("User account not found.");

        if (user.Company is null)
        {
            throw new NotFoundException("No organization profile is associated with this account.");
        }

        return MapEmployer(user.Company);
    }

    public async Task<EmployerProfileDto> UpdateEmployerProfileAsync(Guid userId, UpdateEmployerProfileRequest request, CancellationToken ct = default)
    {
        var user = await _db.Users
            .Include(u => u.Company)
            .FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw new NotFoundException("User account not found.");

        var now = DateTime.UtcNow;
        if (user.Company is null)
        {
            var company = new Company
            {
                Id = Guid.NewGuid(),
                CreatedAt = now,
                IsActive = true
            };
            user.Company = company;
            user.CompanyId = company.Id;
            _db.Companies.Add(company);
        }

        user.Company.Name = request.Name.Trim();
        user.Company.Email = request.Email.Trim().ToLowerInvariant();
        user.Company.PhoneNumber = request.PhoneNumber?.Trim();
        user.Company.Website = request.Website?.Trim();
        user.Company.Description = request.Description?.Trim();
        user.Company.Industry = request.Industry?.Trim();
        user.Company.EmployeeCount = request.EmployeeCount;
        user.Company.HeadquartersLocation = request.HeadquartersLocation?.Trim();
        user.Company.FoundedDate = request.FoundedDate;
        user.Company.UpdatedAt = now;

        await _db.SaveChangesAsync(ct);
        return MapEmployer(user.Company);
    }

    private static SeekerProfileDto MapSeeker(User user, UserProfile? profile) => new()
    {
        UserId = user.Id,
        Email = user.Email,
        FirstName = user.FirstName,
        LastName = user.LastName,
        PhoneNumber = user.PhoneNumber,
        Bio = profile?.Bio,
        Website = profile?.Website,
        Address = profile?.Address,
        City = profile?.City,
        Country = profile?.Country,
        YearsOfExperience = profile?.YearsOfExperience ?? 0,
        CurrentJobTitle = profile?.CurrentJobTitle,
        CreatedAt = user.CreatedAt,
        UpdatedAt = profile?.UpdatedAt ?? user.UpdatedAt
    };

    private static EmployerProfileDto MapEmployer(Company c) => new()
    {
        CompanyId = c.Id,
        Name = c.Name,
        Email = c.Email,
        PhoneNumber = c.PhoneNumber,
        Website = c.Website,
        Description = c.Description,
        LogoUrl = c.LogoUrl,
        Industry = c.Industry,
        EmployeeCount = c.EmployeeCount,
        HeadquartersLocation = c.HeadquartersLocation,
        FoundedDate = c.FoundedDate,
        IsVerified = c.IsVerified,
        CreatedAt = c.CreatedAt,
        UpdatedAt = c.UpdatedAt
    };
}
