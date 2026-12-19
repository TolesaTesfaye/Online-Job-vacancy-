using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineJobVacancy.API.Extensions;
using OnlineJobVacancy.Application.DTOs;
using OnlineJobVacancy.Application.Interfaces;

namespace OnlineJobVacancy.API.Controllers;

[ApiController]
[Route("api/seeker")]
[Authorize(Roles = "JobSeeker")]
public class SeekerController : ControllerBase
{
    private readonly IProfileService _profileService;
    private readonly IResumeService _resumeService;
    private readonly IApplicationService _applicationService;

    public SeekerController(
        IProfileService profileService,
        IResumeService resumeService,
        IApplicationService applicationService)
    {
        _profileService = profileService;
        _resumeService = resumeService;
        _applicationService = applicationService;
    }

    /// <summary>View personal profile (SRS US-08 AC-1).</summary>
    [HttpGet("profile")]
    public async Task<ActionResult<SeekerProfileDto>> GetProfile(CancellationToken ct)
        => Ok(await _profileService.GetSeekerProfileAsync(User.GetUserId(), ct));

    /// <summary>Update personal profile (SRS US-08 AC-2).</summary>
    [HttpPut("profile")]
    public async Task<ActionResult<SeekerProfileDto>> UpdateProfile([FromBody] UpdateSeekerProfileRequest request, CancellationToken ct)
        => Ok(await _profileService.UpdateSeekerProfileAsync(User.GetUserId(), request, ct));

    /// <summary>List uploaded CVs belonging to the current job seeker.</summary>
    [HttpGet("resumes")]
    public async Task<ActionResult<IReadOnlyList<ResumeDto>>> GetResumes(CancellationToken ct)
        => Ok(await _resumeService.GetMyResumesAsync(User.GetUserId(), ct));

    /// <summary>Upload a CV document (SRS US-08 AC-3 & AC-4).</summary>
    [HttpPost("resumes")]
    [RequestSizeLimit(12 * 1024 * 1024)]
    public async Task<ActionResult<ResumeDto>> UploadResume([FromForm] IFormFile file, [FromForm] bool isPrimary = false, CancellationToken ct = default)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new { message = "Please attach a CV file." });
        }

        await using var stream = file.OpenReadStream();
        var result = await _resumeService.UploadAsync(User.GetUserId(), stream, file.FileName, file.Length, isPrimary, ct);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>Delete one of the current job seeker's CVs.</summary>
    [HttpDelete("resumes/{id:guid}")]
    public async Task<IActionResult> DeleteResume(Guid id, CancellationToken ct)
    {
        await _resumeService.DeleteAsync(User.GetUserId(), id, ct);
        return NoContent();
    }

    /// <summary>List submitted applications for status tracking (SRS US-11).</summary>
    [HttpGet("applications")]
    public async Task<ActionResult<IReadOnlyList<ApplicationSummaryDto>>> GetApplications(CancellationToken ct)
        => Ok(await _applicationService.GetSeekerApplicationsAsync(User.GetUserId(), ct));

    /// <summary>Get details of a single submitted application (SRS US-11).</summary>
    [HttpGet("applications/{id:guid}")]
    public async Task<ActionResult<ApplicationDetailDto>> GetApplication(Guid id, CancellationToken ct)
        => Ok(await _applicationService.GetSeekerApplicationByIdAsync(User.GetUserId(), id, ct));
}
