using Microsoft.EntityFrameworkCore;
using OnlineJobVacancy.Application.Common;
using OnlineJobVacancy.Application.DTOs;
using OnlineJobVacancy.Application.Interfaces;
using OnlineJobVacancy.Domain.Entities;
using OnlineJobVacancy.Domain.Enums;
using OnlineJobVacancy.Domain.Exceptions;
using OnlineJobVacancy.Infrastructure.Persistence;

namespace OnlineJobVacancy.Infrastructure.Services;

public class JobService : IJobService
{
    private readonly ApplicationDbContext _db;
    private readonly INotificationService _notifications;

    public JobService(ApplicationDbContext db, INotificationService notifications)
    {
        _db = db;
        _notifications = notifications;
    }

    public async Task<PagedResult<JobSummaryDto>> SearchPublicAsync(JobQueryParams query, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var q = _db.JobVacancies
            .AsNoTracking()
            .Include(j => j.Company)
            .Include(j => j.Category)
            .Include(j => j.Location)
            .Include(j => j.Applications)
            // SRS US-02 AC-2/3 & US-09 AC-4: hide removed or expired vacancies from public search
            .Where(j => j.IsActive && j.DeadlineDate >= now);

        if (!string.IsNullOrWhiteSpace(query.Q))
        {
            var term = query.Q.Trim().ToLower();
            q = q.Where(j =>
                j.Title.ToLower().Contains(term) ||
                j.Description.ToLower().Contains(term) ||
                j.Company.Name.ToLower().Contains(term));
        }

        if (query.CategoryId.HasValue)
            q = q.Where(j => j.CategoryId == query.CategoryId.Value);

        if (query.LocationId.HasValue)
            q = q.Where(j => j.LocationId == query.LocationId.Value);

        if (query.JobType.HasValue)
            q = q.Where(j => j.JobType == query.JobType.Value);

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(j => j.PostedDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<JobSummaryDto>
        {
            Items = items.Select(MapSummary).ToList(),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<JobDetailDto> GetPublicByIdAsync(Guid id, CancellationToken ct = default)
    {
        var job = await _db.JobVacancies
            .Include(j => j.Company)
            .Include(j => j.Category)
            .Include(j => j.Location)
            .Include(j => j.Applications)
            .FirstOrDefaultAsync(j => j.Id == id && j.IsActive && j.DeadlineDate >= DateTime.UtcNow, ct)
            ?? throw new NotFoundException("This job vacancy is no longer available.");

        job.ViewCount += 1;
        await _db.SaveChangesAsync(ct);

        return MapDetail(job);
    }

    public async Task<IReadOnlyList<LookupItemDto>> GetCategoriesAsync(CancellationToken ct = default) =>
        await _db.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .Select(c => new LookupItemDto { Id = c.Id, Name = c.Name })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<LookupItemDto>> GetLocationsAsync(CancellationToken ct = default) =>
        await _db.Locations
            .AsNoTracking()
            .Where(l => l.IsActive)
            .OrderBy(l => l.City)
            .Select(l => new LookupItemDto
            {
                Id = l.Id,
                Name = string.IsNullOrWhiteSpace(l.State) ? $"{l.City}, {l.Country}" : $"{l.City}, {l.State}"
            })
            .ToListAsync(ct);

    public IReadOnlyList<JobTypeItemDto> GetJobTypes() =>
        Enum.GetValues<JobType>()
            .Select(t => new JobTypeItemDto { Id = (int)t, Name = t.ToString() })
            .ToList();

    public async Task<IReadOnlyList<JobSummaryDto>> GetEmployerJobsAsync(Guid employerUserId, CancellationToken ct = default)
    {
        var companyId = await RequireEmployerCompanyIdAsync(employerUserId, ct);
        var items = await _db.JobVacancies
            .AsNoTracking()
            .Include(j => j.Company)
            .Include(j => j.Category)
            .Include(j => j.Location)
            .Include(j => j.Applications)
            .Where(j => j.CompanyId == companyId)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync(ct);

        return items.Select(MapSummary).ToList();
    }

    public async Task<JobDetailDto> GetEmployerJobByIdAsync(Guid employerUserId, Guid jobId, CancellationToken ct = default)
    {
        var companyId = await RequireEmployerCompanyIdAsync(employerUserId, ct);
        var job = await _db.JobVacancies
            .AsNoTracking()
            .Include(j => j.Company)
            .Include(j => j.Category)
            .Include(j => j.Location)
            .Include(j => j.Applications)
            .FirstOrDefaultAsync(j => j.Id == jobId, ct)
            ?? throw new NotFoundException("Job vacancy not found.");

        if (job.CompanyId != companyId)
        {
            throw new ForbiddenException("You can only access vacancies belonging to your organization.");
        }

        return MapDetail(job);
    }

    public async Task<JobDetailDto> CreateEmployerJobAsync(Guid employerUserId, CreateOrUpdateJobRequest request, CancellationToken ct = default)
    {
        var companyId = await RequireEmployerCompanyIdAsync(employerUserId, ct);
        ValidateDeadline(request.DeadlineDate);

        if (request.SalaryMin.HasValue && request.SalaryMax.HasValue && request.SalaryMax < request.SalaryMin)
        {
            throw new BadRequestException("Maximum salary cannot be lower than minimum salary.");
        }

        if (!await _db.Categories.AnyAsync(c => c.Id == request.CategoryId && c.IsActive, ct))
            throw new BadRequestException("Selected job category does not exist.");

        if (!await _db.Locations.AnyAsync(l => l.Id == request.LocationId && l.IsActive, ct))
            throw new BadRequestException("Selected location does not exist.");

        var now = DateTime.UtcNow;
        var job = new JobVacancy
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId,
            CategoryId = request.CategoryId,
            LocationId = request.LocationId,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Requirements = request.Requirements.Trim(),
            Benefits = request.Benefits?.Trim(),
            JobType = request.JobType,
            ExperienceLevel = request.ExperienceLevel,
            NumberOfPositions = request.NumberOfPositions,
            SalaryMin = request.SalaryMin,
            SalaryMax = request.SalaryMax,
            SalaryCurrency = string.IsNullOrWhiteSpace(request.SalaryCurrency) ? "USD" : request.SalaryCurrency.Trim().ToUpperInvariant(),
            PostedDate = now,
            DeadlineDate = DateTime.SpecifyKind(request.DeadlineDate, DateTimeKind.Utc),
            CreatedAt = now,
            UpdatedAt = now,
            IsActive = true
        };

        _db.JobVacancies.Add(job);
        await _db.SaveChangesAsync(ct);

        var detail = await LoadJobDetailAsync(job.Id, ct);
        await _notifications.NotifyActiveSeekersAsync(
            "New job vacancy posted",
            $"{detail.CompanyName} posted {detail.Title} in {detail.LocationName}.",
            "vacancy",
            "seeker-jobs",
            ct);

        return detail;
    }

    public async Task<JobDetailDto> UpdateEmployerJobAsync(Guid employerUserId, Guid jobId, CreateOrUpdateJobRequest request, CancellationToken ct = default)
    {
        var companyId = await RequireEmployerCompanyIdAsync(employerUserId, ct);
        var job = await _db.JobVacancies.FirstOrDefaultAsync(j => j.Id == jobId, ct)
            ?? throw new NotFoundException("Job vacancy not found.");

        if (job.CompanyId != companyId)
        {
            throw new ForbiddenException("You can only edit vacancies belonging to your organization.");
        }

        ValidateDeadline(request.DeadlineDate);

        job.Title = request.Title.Trim();
        job.Description = request.Description.Trim();
        job.Requirements = request.Requirements.Trim();
        job.Benefits = request.Benefits?.Trim();
        job.CategoryId = request.CategoryId;
        job.LocationId = request.LocationId;
        job.JobType = request.JobType;
        job.ExperienceLevel = request.ExperienceLevel;
        job.NumberOfPositions = request.NumberOfPositions;
        job.SalaryMin = request.SalaryMin;
        job.SalaryMax = request.SalaryMax;
        job.SalaryCurrency = string.IsNullOrWhiteSpace(request.SalaryCurrency) ? "USD" : request.SalaryCurrency.Trim().ToUpperInvariant();
        job.DeadlineDate = DateTime.SpecifyKind(request.DeadlineDate, DateTimeKind.Utc);
        job.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return await LoadJobDetailAsync(job.Id, ct);
    }

    public async Task DeleteEmployerJobAsync(Guid employerUserId, Guid jobId, CancellationToken ct = default)
    {
        var companyId = await RequireEmployerCompanyIdAsync(employerUserId, ct);
        var job = await _db.JobVacancies.FirstOrDefaultAsync(j => j.Id == jobId, ct)
            ?? throw new NotFoundException("Job vacancy not found.");

        if (job.CompanyId != companyId)
        {
            throw new ForbiddenException("You can only delete vacancies belonging to your organization.");
        }

        // Soft delete keeps submitted applications auditable while removing from active listings (US-05 AC-3)
        job.IsActive = false;
        job.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
    }

    private async Task<Guid> RequireEmployerCompanyIdAsync(Guid employerUserId, CancellationToken ct)
    {
        var companyId = await _db.Users
            .AsNoTracking()
            .Where(u => u.Id == employerUserId)
            .Select(u => u.CompanyId)
            .FirstOrDefaultAsync(ct);

        if (!companyId.HasValue)
        {
            throw new BadRequestException("Please complete your organization profile before managing vacancies.");
        }

        return companyId.Value;
    }

    private static void ValidateDeadline(DateTime deadlineDate)
    {
        // SRS US-05 AC-4: reject deadline earlier than the current date
        if (deadlineDate.Date < DateTime.UtcNow.Date)
        {
            throw new BadRequestException("Application deadline cannot be earlier than today.");
        }
    }

    private async Task<JobDetailDto> LoadJobDetailAsync(Guid jobId, CancellationToken ct)
    {
        var job = await _db.JobVacancies
            .AsNoTracking()
            .Include(j => j.Company)
            .Include(j => j.Category)
            .Include(j => j.Location)
            .Include(j => j.Applications)
            .FirstAsync(j => j.Id == jobId, ct);

        return MapDetail(job);
    }

    public static JobSummaryDto MapSummary(JobVacancy j) => new()
    {
        Id = j.Id,
        Title = j.Title,
        CompanyId = j.CompanyId,
        CompanyName = j.Company.Name,
        CategoryId = j.CategoryId,
        CategoryName = j.Category.Name,
        LocationId = j.LocationId,
        LocationName = string.IsNullOrWhiteSpace(j.Location.State) ? $"{j.Location.City}, {j.Location.Country}" : $"{j.Location.City}, {j.Location.State}",
        JobType = j.JobType.ToString(),
        ExperienceLevel = j.ExperienceLevel.ToString(),
        NumberOfPositions = j.NumberOfPositions,
        SalaryMin = j.SalaryMin,
        SalaryMax = j.SalaryMax,
        SalaryCurrency = j.SalaryCurrency,
        PostedDate = j.PostedDate,
        DeadlineDate = j.DeadlineDate,
        IsActive = j.IsActive,
        ApplicantCount = j.Applications.Count
    };

    private static JobDetailDto MapDetail(JobVacancy j)
    {
        var summary = MapSummary(j);
        return new JobDetailDto
        {
            Id = summary.Id,
            Title = summary.Title,
            CompanyId = summary.CompanyId,
            CompanyName = summary.CompanyName,
            CategoryId = summary.CategoryId,
            CategoryName = summary.CategoryName,
            LocationId = summary.LocationId,
            LocationName = summary.LocationName,
            JobType = summary.JobType,
            ExperienceLevel = summary.ExperienceLevel,
            NumberOfPositions = summary.NumberOfPositions,
            SalaryMin = summary.SalaryMin,
            SalaryMax = summary.SalaryMax,
            SalaryCurrency = summary.SalaryCurrency,
            PostedDate = summary.PostedDate,
            DeadlineDate = summary.DeadlineDate,
            IsActive = summary.IsActive,
            ApplicantCount = summary.ApplicantCount,
            Description = j.Description,
            Requirements = j.Requirements,
            Benefits = j.Benefits,
            CompanyDescription = j.Company.Description,
            CompanyWebsite = j.Company.Website,
            CompanyIndustry = j.Company.Industry,
            ViewCount = j.ViewCount
        };
    }
}
