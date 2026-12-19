using Microsoft.EntityFrameworkCore;
using OnlineJobVacancy.Application.DTOs;
using OnlineJobVacancy.Application.Interfaces;
using OnlineJobVacancy.Domain.Entities;
using OnlineJobVacancy.Domain.Enums;
using OnlineJobVacancy.Domain.Exceptions;
using OnlineJobVacancy.Infrastructure.Persistence;

namespace OnlineJobVacancy.Infrastructure.Services;

public class ResumeService : IResumeService
{
    private readonly ApplicationDbContext _db;
    private readonly IFileStorageService _fileStorage;

    public ResumeService(ApplicationDbContext db, IFileStorageService fileStorage)
    {
        _db = db;
        _fileStorage = fileStorage;
    }

    public async Task<IReadOnlyList<ResumeDto>> GetMyResumesAsync(Guid userId, CancellationToken ct = default)
    {
        var resumes = await _db.Resumes
            .AsNoTracking()
            .Where(r => r.UserId == userId && r.IsActive)
            .OrderByDescending(r => r.IsPrimary)
            .ThenByDescending(r => r.UploadedDate)
            .ToListAsync(ct);

        return resumes.Select(Map).ToList();
    }

    public async Task<ResumeDto> UploadAsync(
        Guid userId,
        Stream content,
        string originalFileName,
        long fileSizeBytes,
        bool isPrimary,
        CancellationToken ct = default)
    {
        var (storedPath, safeFileName) = await _fileStorage.SaveResumeAsync(content, originalFileName, fileSizeBytes, ct);
        var now = DateTime.UtcNow;

        if (isPrimary)
        {
            var existing = await _db.Resumes.Where(r => r.UserId == userId && r.IsActive && r.IsPrimary).ToListAsync(ct);
            foreach (var r in existing) r.IsPrimary = false;
        }
        else
        {
            var hasAny = await _db.Resumes.AnyAsync(r => r.UserId == userId && r.IsActive, ct);
            if (!hasAny) isPrimary = true;
        }

        var resume = new Resume
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            FileName = safeFileName,
            FileUrl = storedPath,
            IsPrimary = isPrimary,
            IsActive = true,
            UploadedDate = now,
            UpdatedDate = now
        };

        _db.Resumes.Add(resume);
        await _db.SaveChangesAsync(ct);

        return Map(resume);
    }

    public async Task DeleteAsync(Guid userId, Guid resumeId, CancellationToken ct = default)
    {
        var resume = await _db.Resumes
            .FirstOrDefaultAsync(r => r.Id == resumeId && r.IsActive, ct)
            ?? throw new NotFoundException("CV document not found.");

        if (resume.UserId != userId)
        {
            throw new ForbiddenException("You can only delete your own CV documents.");
        }

        var usedInApplication = await _db.Applications.AnyAsync(a => a.ResumeId == resumeId, ct);
        resume.IsActive = false;
        resume.IsPrimary = false;
        resume.UpdatedDate = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        if (!usedInApplication)
        {
            _fileStorage.DeleteIfExists(resume.FileUrl);
        }
    }

    public async Task<(Stream Content, string ContentType, string FileName)> DownloadAsync(
        Guid requesterId,
        UserRole requesterRole,
        Guid resumeId,
        CancellationToken ct = default)
    {
        var resume = await _db.Resumes
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == resumeId, ct)
            ?? throw new NotFoundException("CV document not found.");

        var allowed = requesterRole == UserRole.Admin || resume.UserId == requesterId;

        if (!allowed && requesterRole == UserRole.Employer)
        {
            var employerCompanyId = await _db.Users
                .AsNoTracking()
                .Where(u => u.Id == requesterId)
                .Select(u => u.CompanyId)
                .FirstOrDefaultAsync(ct);

            if (employerCompanyId.HasValue)
            {
                allowed = await _db.Applications
                    .Include(a => a.JobVacancy)
                    .AnyAsync(a => a.ResumeId == resumeId && a.JobVacancy.CompanyId == employerCompanyId.Value, ct);
            }
        }

        if (!allowed)
        {
            throw new ForbiddenException("You are not authorized to download this CV.");
        }

        var (stream, contentType) = await _fileStorage.OpenReadAsync(resume.FileUrl, ct);
        return (stream, contentType, resume.FileName);
    }

    private static ResumeDto Map(Resume r) => new()
    {
        Id = r.Id,
        UserId = r.UserId,
        FileName = r.FileName,
        IsPrimary = r.IsPrimary,
        UploadedDate = r.UploadedDate,
        UpdatedDate = r.UpdatedDate,
        DownloadUrl = $"/api/resumes/{r.Id}/download"
    };
}
