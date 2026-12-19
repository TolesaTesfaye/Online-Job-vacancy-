using Microsoft.EntityFrameworkCore;
using OnlineJobVacancy.Application.Common;
using OnlineJobVacancy.Application.DTOs;
using OnlineJobVacancy.Application.Interfaces;
using OnlineJobVacancy.Domain.Entities;
using OnlineJobVacancy.Domain.Enums;
using OnlineJobVacancy.Domain.Exceptions;
using OnlineJobVacancy.Infrastructure.Persistence;

namespace OnlineJobVacancy.Infrastructure.Services;

public class AdminService : IAdminService
{
    private readonly ApplicationDbContext _db;

    public AdminService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<AdminDashboardDto> GetDashboardAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        return new AdminDashboardDto
        {
            TotalUsers = await _db.Users.CountAsync(ct),
            TotalEmployers = await _db.Users.CountAsync(u => u.UserRole == UserRole.Employer, ct),
            TotalJobSeekers = await _db.Users.CountAsync(u => u.UserRole == UserRole.JobSeeker, ct),
            TotalVacancies = await _db.JobVacancies.CountAsync(ct),
            ActiveVacancies = await _db.JobVacancies.CountAsync(j => j.IsActive && j.DeadlineDate >= now, ct),
            TotalApplications = await _db.Applications.CountAsync(ct),
            ShortlistedApplications = await _db.Applications.CountAsync(a => a.ApplicationStatusId == (int)ApplicationStatusEnum.Shortlisted, ct)
        };
    }

    public async Task<PagedResult<AdminUserDto>> GetUsersAsync(
        string? q,
        UserRole? role,
        bool? isActive,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.Users
            .AsNoTracking()
            .Include(u => u.Company)
            .Include(u => u.Applications)
            .Include(u => u.Resumes)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(u =>
                u.Email.ToLower().Contains(term) ||
                u.FirstName.ToLower().Contains(term) ||
                u.LastName.ToLower().Contains(term));
        }

        if (role.HasValue)
            query = query.Where(u => u.UserRole == role.Value);

        if (isActive.HasValue)
            query = query.Where(u => u.IsActive == isActive.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<AdminUserDto>
        {
            Items = items.Select(MapUser).ToList(),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<AdminUserDto> GetUserByIdAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _db.Users
            .AsNoTracking()
            .Include(u => u.Company)
            .Include(u => u.Applications)
            .Include(u => u.Resumes)
            .FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw new NotFoundException("User account not found.");

        return MapUser(user);
    }

    public async Task<AdminUserDto> UpdateUserStatusAsync(Guid adminUserId, Guid targetUserId, bool isActive, CancellationToken ct = default)
    {
        if (adminUserId == targetUserId && !isActive)
        {
            throw new BadRequestException("Administrators cannot disable their own account.");
        }

        var user = await _db.Users
            .Include(u => u.Company)
            .Include(u => u.Applications)
            .Include(u => u.Resumes)
            .FirstOrDefaultAsync(u => u.Id == targetUserId, ct)
            ?? throw new NotFoundException("User account not found.");

        user.IsActive = isActive;
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        return MapUser(user);
    }

    public async Task<PagedResult<JobSummaryDto>> GetAllJobsAsync(
        string? q,
        bool? isActive,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.JobVacancies
            .AsNoTracking()
            .Include(j => j.Company)
            .Include(j => j.Category)
            .Include(j => j.Location)
            .Include(j => j.Applications)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(j =>
                j.Title.ToLower().Contains(term) ||
                j.Company.Name.ToLower().Contains(term));
        }

        if (isActive.HasValue)
            query = query.Where(j => j.IsActive == isActive.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(j => j.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<JobSummaryDto>
        {
            Items = items.Select(JobService.MapSummary).ToList(),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task RemoveJobAsync(Guid jobId, CancellationToken ct = default)
    {
        var job = await _db.JobVacancies.FirstOrDefaultAsync(j => j.Id == jobId, ct)
            ?? throw new NotFoundException("Job vacancy not found.");

        // SRS US-02 AC-2: removed policy-violating vacancies disappear from public listings
        job.IsActive = false;
        job.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
    }

    private static AdminUserDto MapUser(User u) => new()
    {
        Id = u.Id,
        Email = u.Email,
        FirstName = u.FirstName,
        LastName = u.LastName,
        PhoneNumber = u.PhoneNumber,
        Role = u.UserRole.ToString(),
        IsActive = u.IsActive,
        CompanyName = u.Company?.Name,
        CreatedAt = u.CreatedAt,
        UpdatedAt = u.UpdatedAt,
        ApplicationsCount = u.Applications.Count,
        ResumesCount = u.Resumes.Count(r => r.IsActive)
    };
}
