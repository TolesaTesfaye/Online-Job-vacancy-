using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineJobVacancy.API.Extensions;
using OnlineJobVacancy.Application.DTOs;
using OnlineJobVacancy.Application.Interfaces;
using OnlineJobVacancy.Domain.Enums;

namespace OnlineJobVacancy.API.Controllers;

[ApiController]
[Route("api/employer")]
[Authorize(Roles = "Employer")]
public class EmployerController : ControllerBase
{
    private readonly IProfileService _profileService;
    private readonly IJobService _jobService;
    private readonly IApplicationService _applicationService;

    public EmployerController(
        IProfileService profileService,
        IJobService jobService,
        IApplicationService applicationService)
    {
        _profileService = profileService;
        _jobService = jobService;
        _applicationService = applicationService;
    }

    /// <summary>Get organization profile (SRS US-04 AC-1).</summary>
    [HttpGet("profile")]
    public async Task<ActionResult<EmployerProfileDto>> GetProfile(CancellationToken ct)
        => Ok(await _profileService.GetEmployerProfileAsync(User.GetUserId(), ct));

    /// <summary>Update organization profile (SRS US-04 AC-2 & AC-3).</summary>
    [HttpPut("profile")]
    public async Task<ActionResult<EmployerProfileDto>> UpdateProfile([FromBody] UpdateEmployerProfileRequest request, CancellationToken ct)
        => Ok(await _profileService.UpdateEmployerProfileAsync(User.GetUserId(), request, ct));

    /// <summary>List vacancies posted by this employer (SRS US-05).</summary>
    [HttpGet("jobs")]
    public async Task<ActionResult<IReadOnlyList<JobSummaryDto>>> GetJobs(CancellationToken ct)
        => Ok(await _jobService.GetEmployerJobsAsync(User.GetUserId(), ct));

    /// <summary>Get a single vacancy owned by this employer for editing (SRS US-05).</summary>
    [HttpGet("jobs/{id:guid}")]
    public async Task<ActionResult<JobDetailDto>> GetJob(Guid id, CancellationToken ct)
        => Ok(await _jobService.GetEmployerJobByIdAsync(User.GetUserId(), id, ct));

    /// <summary>Create and publish a new job vacancy (SRS US-05 AC-1 & AC-4).</summary>
    [HttpPost("jobs")]
    public async Task<ActionResult<JobDetailDto>> CreateJob([FromBody] CreateOrUpdateJobRequest request, CancellationToken ct)
    {
        var result = await _jobService.CreateEmployerJobAsync(User.GetUserId(), request, ct);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>Update an existing job vacancy (SRS US-05 AC-2).</summary>
    [HttpPut("jobs/{id:guid}")]
    public async Task<ActionResult<JobDetailDto>> UpdateJob(Guid id, [FromBody] CreateOrUpdateJobRequest request, CancellationToken ct)
        => Ok(await _jobService.UpdateEmployerJobAsync(User.GetUserId(), id, request, ct));

    /// <summary>Remove (soft-delete) a job vacancy from active listings (SRS US-05 AC-3).</summary>
    [HttpDelete("jobs/{id:guid}")]
    public async Task<IActionResult> DeleteJob(Guid id, CancellationToken ct)
    {
        await _jobService.DeleteEmployerJobAsync(User.GetUserId(), id, ct);
        return NoContent();
    }

    /// <summary>List applications submitted to this employer's vacancies (SRS US-06 AC-1 & AC-4).</summary>
    [HttpGet("applications")]
    public async Task<ActionResult<IReadOnlyList<ApplicationSummaryDto>>> GetApplications(
        [FromQuery] Guid? jobId,
        [FromQuery] ApplicationStatusEnum? status,
        CancellationToken ct)
        => Ok(await _applicationService.GetEmployerApplicationsAsync(User.GetUserId(), jobId, status, ct));

    /// <summary>View applicant profile and CV details for one application (SRS US-06 AC-2 & AC-4).</summary>
    [HttpGet("applications/{id:guid}")]
    public async Task<ActionResult<ApplicationDetailDto>> GetApplication(Guid id, CancellationToken ct)
        => Ok(await _applicationService.GetEmployerApplicationByIdAsync(User.GetUserId(), id, ct));

    /// <summary>Update an application status: UnderReview, Shortlisted, Rejected, Accepted (SRS US-06 AC-3).</summary>
    [HttpPatch("applications/{id:guid}/status")]
    public async Task<ActionResult<ApplicationDetailDto>> UpdateApplicationStatus(
        Guid id,
        [FromBody] UpdateApplicationStatusRequest request,
        CancellationToken ct)
        => Ok(await _applicationService.UpdateStatusAsync(User.GetUserId(), id, request, ct));
}
