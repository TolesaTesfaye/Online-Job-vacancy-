using OnlineJobVacancy.Application.Common;
using OnlineJobVacancy.Application.DTOs;
using OnlineJobVacancy.Domain.Entities;
using OnlineJobVacancy.Domain.Enums;

namespace OnlineJobVacancy.Application.Interfaces;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(User user);
    Guid? ValidateTokenAndGetUserId(string token);
}

public interface IFileStorageService
{
    Task<(string StoredPath, string SafeFileName)> SaveResumeAsync(
        Stream content,
        string originalFileName,
        long fileSizeBytes,
        CancellationToken cancellationToken = default);

    Task<(Stream Content, string ContentType)> OpenReadAsync(
        string storedPath,
        CancellationToken cancellationToken = default);

    void DeleteIfExists(string storedPath);
}

public interface IAuthService
{
    Task<AuthResponse> RegisterSeekerAsync(RegisterSeekerRequest request, CancellationToken ct = default);
    Task<AuthResponse> RegisterEmployerAsync(RegisterEmployerRequest request, CancellationToken ct = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<AuthUserDto> GetCurrentUserAsync(Guid userId, CancellationToken ct = default);
}

public interface IProfileService
{
    Task<SeekerProfileDto> GetSeekerProfileAsync(Guid userId, CancellationToken ct = default);
    Task<SeekerProfileDto> UpdateSeekerProfileAsync(Guid userId, UpdateSeekerProfileRequest request, CancellationToken ct = default);
    Task<EmployerProfileDto> GetEmployerProfileAsync(Guid userId, CancellationToken ct = default);
    Task<EmployerProfileDto> UpdateEmployerProfileAsync(Guid userId, UpdateEmployerProfileRequest request, CancellationToken ct = default);
}

public interface IResumeService
{
    Task<IReadOnlyList<ResumeDto>> GetMyResumesAsync(Guid userId, CancellationToken ct = default);
    Task<ResumeDto> UploadAsync(Guid userId, Stream content, string originalFileName, long fileSizeBytes, bool isPrimary, CancellationToken ct = default);
    Task DeleteAsync(Guid userId, Guid resumeId, CancellationToken ct = default);
    Task<(Stream Content, string ContentType, string FileName)> DownloadAsync(Guid requesterId, UserRole requesterRole, Guid resumeId, CancellationToken ct = default);
}

public interface IJobService
{
    Task<PagedResult<JobSummaryDto>> SearchPublicAsync(JobQueryParams query, CancellationToken ct = default);
    Task<JobDetailDto> GetPublicByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<LookupItemDto>> GetCategoriesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LookupItemDto>> GetLocationsAsync(CancellationToken ct = default);
    IReadOnlyList<JobTypeItemDto> GetJobTypes();

    Task<IReadOnlyList<JobSummaryDto>> GetEmployerJobsAsync(Guid employerUserId, CancellationToken ct = default);
    Task<JobDetailDto> GetEmployerJobByIdAsync(Guid employerUserId, Guid jobId, CancellationToken ct = default);
    Task<JobDetailDto> CreateEmployerJobAsync(Guid employerUserId, CreateOrUpdateJobRequest request, CancellationToken ct = default);
    Task<JobDetailDto> UpdateEmployerJobAsync(Guid employerUserId, Guid jobId, CreateOrUpdateJobRequest request, CancellationToken ct = default);
    Task DeleteEmployerJobAsync(Guid employerUserId, Guid jobId, CancellationToken ct = default);
}

public interface IApplicationService
{
    Task<ApplicationDetailDto> ApplyAsync(Guid seekerUserId, Guid jobId, ApplyForJobRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<ApplicationSummaryDto>> GetSeekerApplicationsAsync(Guid seekerUserId, CancellationToken ct = default);
    Task<ApplicationDetailDto> GetSeekerApplicationByIdAsync(Guid seekerUserId, Guid applicationId, CancellationToken ct = default);

    Task<IReadOnlyList<ApplicationSummaryDto>> GetEmployerApplicationsAsync(Guid employerUserId, Guid? jobId, ApplicationStatusEnum? status, CancellationToken ct = default);
    Task<ApplicationDetailDto> GetEmployerApplicationByIdAsync(Guid employerUserId, Guid applicationId, CancellationToken ct = default);
    Task<ApplicationDetailDto> UpdateStatusAsync(Guid employerUserId, Guid applicationId, UpdateApplicationStatusRequest request, CancellationToken ct = default);
}

public interface IAdminService
{
    Task<AdminDashboardDto> GetDashboardAsync(CancellationToken ct = default);
    Task<PagedResult<AdminUserDto>> GetUsersAsync(string? q, UserRole? role, bool? isActive, int page = 1, int pageSize = 20, CancellationToken ct = default);
    Task<AdminUserDto> GetUserByIdAsync(Guid userId, CancellationToken ct = default);
    Task<AdminUserDto> UpdateUserStatusAsync(Guid adminUserId, Guid targetUserId, bool isActive, CancellationToken ct = default);
    Task<PagedResult<JobSummaryDto>> GetAllJobsAsync(string? q, bool? isActive, int page = 1, int pageSize = 20, CancellationToken ct = default);
    Task RemoveJobAsync(Guid jobId, CancellationToken ct = default);
}

public interface INotificationService
{
    Task<NotificationListDto> GetForUserAsync(Guid userId, int take = 25, CancellationToken ct = default);
    Task MarkAsReadAsync(Guid userId, Guid notificationId, CancellationToken ct = default);
    Task MarkAllAsReadAsync(Guid userId, CancellationToken ct = default);
    Task CreateAsync(Guid userId, string title, string message, string type, string? link = null, CancellationToken ct = default);
    Task NotifyCompanyAsync(Guid companyId, string title, string message, string type, string? link = null, CancellationToken ct = default);
    Task NotifyActiveSeekersAsync(string title, string message, string type, string? link = null, CancellationToken ct = default);
}
