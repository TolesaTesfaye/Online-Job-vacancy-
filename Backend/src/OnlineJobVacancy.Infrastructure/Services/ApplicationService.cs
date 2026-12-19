using Microsoft.EntityFrameworkCore;
using OnlineJobVacancy.Application.DTOs;
using OnlineJobVacancy.Application.Interfaces;
using OnlineJobVacancy.Domain.Entities;
using OnlineJobVacancy.Domain.Enums;
using OnlineJobVacancy.Domain.Exceptions;
using OnlineJobVacancy.Infrastructure.Persistence;
using DomainApplication = OnlineJobVacancy.Domain.Entities.Application;

namespace OnlineJobVacancy.Infrastructure.Services;

public class ApplicationService : IApplicationService
{
    private readonly ApplicationDbContext _db;
    private readonly INotificationService _notifications;

    public ApplicationService(ApplicationDbContext db, INotificationService notifications)
    {
        _db = db;
        _notifications = notifications;
    }

    public async Task<ApplicationDetailDto> ApplyAsync(Guid seekerUserId, Guid jobId, ApplyForJobRequest request, CancellationToken ct = default)
    {
        var job = await _db.JobVacancies
            .Include(j => j.Company)
            .Include(j => j.Location)
            .FirstOrDefaultAsync(j => j.Id == jobId, ct)
            ?? throw new NotFoundException("Job vacancy not found.");

        // SRS US-10 AC-3: reject expired or closed vacancies
        if (!job.IsActive || job.DeadlineDate < DateTime.UtcNow)
        {
            throw new BadRequestException("This vacancy has expired or is no longer accepting applications.");
        }

        // SRS US-10 AC-2: prevent duplicate applications
        var alreadyApplied = await _db.Applications
            .AnyAsync(a => a.UserId == seekerUserId && a.JobVacancyId == jobId, ct);
        if (alreadyApplied)
        {
            throw new ConflictException("You have already applied for this vacancy.");
        }

        // SRS US-10 AC-1: resume must belong to the current seeker
        var resume = await _db.Resumes
            .FirstOrDefaultAsync(r => r.Id == request.ResumeId && r.UserId == seekerUserId && r.IsActive, ct)
            ?? throw new BadRequestException("Please select a valid CV uploaded to your account.");

        var now = DateTime.UtcNow;
        var app = new DomainApplication
        {
            Id = Guid.NewGuid(),
            UserId = seekerUserId,
            JobVacancyId = jobId,
            ResumeId = resume.Id,
            ApplicationStatusId = (int)ApplicationStatusEnum.Submitted,
            CoverLetter = request.CoverLetter?.Trim(),
            AppliedDate = now,
            UpdatedDate = now
        };

        _db.Applications.Add(app);
        await _db.SaveChangesAsync(ct);

        var detail = await LoadDetailAsync(app.Id, ct);
        await _notifications.NotifyCompanyAsync(
            job.CompanyId,
            "New job application",
            $"{detail.ApplicantName} applied for {job.Title}.",
            "application",
            "employer-applicants",
            ct);

        return detail;
    }

    public async Task<IReadOnlyList<ApplicationSummaryDto>> GetSeekerApplicationsAsync(Guid seekerUserId, CancellationToken ct = default)
    {
        var items = await _db.Applications
            .AsNoTracking()
            .Include(a => a.JobVacancy).ThenInclude(j => j.Company)
            .Include(a => a.JobVacancy).ThenInclude(j => j.Location)
            .Include(a => a.User)
            .Include(a => a.ApplicationStatus)
            .Include(a => a.Resume)
            .Where(a => a.UserId == seekerUserId)
            .OrderByDescending(a => a.AppliedDate)
            .ToListAsync(ct);

        return items.Select(MapSummary).ToList();
    }

    public async Task<ApplicationDetailDto> GetSeekerApplicationByIdAsync(Guid seekerUserId, Guid applicationId, CancellationToken ct = default)
    {
        var app = await _db.Applications
            .AsNoTracking()
            .Where(a => a.Id == applicationId)
            .Select(a => new { a.Id, a.UserId })
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Application not found.");

        if (app.UserId != seekerUserId)
        {
            throw new ForbiddenException("You can only view your own applications.");
        }

        return await LoadDetailAsync(applicationId, ct);
    }

    public async Task<IReadOnlyList<ApplicationSummaryDto>> GetEmployerApplicationsAsync(
        Guid employerUserId,
        Guid? jobId,
        ApplicationStatusEnum? status,
        CancellationToken ct = default)
    {
        var companyId = await RequireEmployerCompanyIdAsync(employerUserId, ct);

        var q = _db.Applications
            .AsNoTracking()
            .Include(a => a.JobVacancy).ThenInclude(j => j.Company)
            .Include(a => a.JobVacancy).ThenInclude(j => j.Location)
            .Include(a => a.User)
            .Include(a => a.ApplicationStatus)
            .Include(a => a.Resume)
            // SRS US-06 AC-1 & AC-4: strictly scope to employer's own vacancies
            .Where(a => a.JobVacancy.CompanyId == companyId);

        if (jobId.HasValue)
            q = q.Where(a => a.JobVacancyId == jobId.Value);

        if (status.HasValue)
            q = q.Where(a => a.ApplicationStatusId == (int)status.Value);

        var items = await q.OrderByDescending(a => a.AppliedDate).ToListAsync(ct);
        return items.Select(MapSummary).ToList();
    }

    public async Task<ApplicationDetailDto> GetEmployerApplicationByIdAsync(Guid employerUserId, Guid applicationId, CancellationToken ct = default)
    {
        var companyId = await RequireEmployerCompanyIdAsync(employerUserId, ct);
        var appCompanyId = await _db.Applications
            .AsNoTracking()
            .Include(a => a.JobVacancy)
            .Where(a => a.Id == applicationId)
            .Select(a => (Guid?)a.JobVacancy.CompanyId)
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Application not found.");

        if (appCompanyId != companyId)
        {
            throw new ForbiddenException("You are not authorized to access another employer's applications.");
        }

        return await LoadDetailAsync(applicationId, ct);
    }

    public async Task<ApplicationDetailDto> UpdateStatusAsync(
        Guid employerUserId,
        Guid applicationId,
        UpdateApplicationStatusRequest request,
        CancellationToken ct = default)
    {
        var companyId = await RequireEmployerCompanyIdAsync(employerUserId, ct);
        var app = await _db.Applications
            .Include(a => a.JobVacancy)
            .FirstOrDefaultAsync(a => a.Id == applicationId, ct)
            ?? throw new NotFoundException("Application not found.");

        if (app.JobVacancy.CompanyId != companyId)
        {
            throw new ForbiddenException("You are not authorized to update another employer's applications.");
        }

        app.ApplicationStatusId = (int)request.Status;
        app.RejectionReason = request.Status == ApplicationStatusEnum.Rejected ? request.RejectionReason?.Trim() : null;
        if (request.Rating.HasValue) app.Rating = request.Rating;
        app.UpdatedDate = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        var updated = await LoadDetailAsync(app.Id, ct);

        await _notifications.CreateAsync(
            app.UserId,
            "Application status updated",
            $"Your application for {updated.JobTitle} at {updated.CompanyName} is now {updated.Status}.",
            "status",
            "seeker-applications",
            ct);

        return updated;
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
            throw new BadRequestException("No organization is linked to this employer account.");
        }

        return companyId.Value;
    }

    private async Task<ApplicationDetailDto> LoadDetailAsync(Guid id, CancellationToken ct)
    {
        var a = await _db.Applications
            .AsNoTracking()
            .Include(x => x.JobVacancy).ThenInclude(j => j.Company)
            .Include(x => x.JobVacancy).ThenInclude(j => j.Location)
            .Include(x => x.User).ThenInclude(u => u.UserProfile)
            .Include(x => x.ApplicationStatus)
            .Include(x => x.Resume)
            .FirstAsync(x => x.Id == id, ct);

        var summary = MapSummary(a);
        return new ApplicationDetailDto
        {
            Id = summary.Id,
            JobVacancyId = summary.JobVacancyId,
            JobTitle = summary.JobTitle,
            CompanyName = summary.CompanyName,
            LocationName = summary.LocationName,
            ApplicantId = summary.ApplicantId,
            ApplicantName = summary.ApplicantName,
            ApplicantEmail = summary.ApplicantEmail,
            StatusId = summary.StatusId,
            Status = summary.Status,
            ResumeId = summary.ResumeId,
            ResumeFileName = summary.ResumeFileName,
            ResumeDownloadUrl = summary.ResumeDownloadUrl,
            AppliedDate = summary.AppliedDate,
            UpdatedDate = summary.UpdatedDate,
            CoverLetter = a.CoverLetter,
            RejectionReason = a.RejectionReason,
            Rating = a.Rating,
            ApplicantPhone = a.User.PhoneNumber,
            ApplicantBio = a.User.UserProfile?.Bio,
            ApplicantJobTitle = a.User.UserProfile?.CurrentJobTitle,
            ApplicantYearsOfExperience = a.User.UserProfile?.YearsOfExperience ?? 0,
            ApplicantCity = a.User.UserProfile?.City,
            ApplicantCountry = a.User.UserProfile?.Country
        };
    }

    private static ApplicationSummaryDto MapSummary(DomainApplication a) => new()
    {
        Id = a.Id,
        JobVacancyId = a.JobVacancyId,
        JobTitle = a.JobVacancy.Title,
        CompanyName = a.JobVacancy.Company.Name,
        LocationName = string.IsNullOrWhiteSpace(a.JobVacancy.Location.State)
            ? $"{a.JobVacancy.Location.City}, {a.JobVacancy.Location.Country}"
            : $"{a.JobVacancy.Location.City}, {a.JobVacancy.Location.State}",
        ApplicantId = a.UserId,
        ApplicantName = $"{a.User.FirstName} {a.User.LastName}".Trim(),
        ApplicantEmail = a.User.Email,
        StatusId = a.ApplicationStatusId,
        Status = a.ApplicationStatus.Status,
        ResumeId = a.ResumeId,
        ResumeFileName = a.Resume.FileName,
        ResumeDownloadUrl = $"/api/resumes/{a.ResumeId}/download",
        AppliedDate = a.AppliedDate,
        UpdatedDate = a.UpdatedDate
    };
}
