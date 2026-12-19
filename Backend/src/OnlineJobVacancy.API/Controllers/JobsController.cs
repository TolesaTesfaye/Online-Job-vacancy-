using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineJobVacancy.API.Extensions;
using OnlineJobVacancy.Application.Common;
using OnlineJobVacancy.Application.DTOs;
using OnlineJobVacancy.Application.Interfaces;

namespace OnlineJobVacancy.API.Controllers;

[ApiController]
[Route("api")]
public class JobsController : ControllerBase
{
    private readonly IJobService _jobService;
    private readonly IApplicationService _applicationService;

    public JobsController(IJobService jobService, IApplicationService applicationService)
    {
        _jobService = jobService;
        _applicationService = applicationService;
    }

    /// <summary>Search and filter active, non-expired job vacancies (SRS US-09).</summary>
    [HttpGet("jobs")]
    [AllowAnonymous]
    public async Task<ActionResult<PagedResult<JobSummaryDto>>> Search([FromQuery] JobQueryParams query, CancellationToken ct)
    {
        return Ok(await _jobService.SearchPublicAsync(query, ct));
    }

    /// <summary>Get details of a single active job vacancy (SRS US-09).</summary>
    [HttpGet("jobs/{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<JobDetailDto>> GetById(Guid id, CancellationToken ct)
    {
        return Ok(await _jobService.GetPublicByIdAsync(id, ct));
    }

    /// <summary>Submit an application for an active job vacancy (SRS US-10).</summary>
    [HttpPost("jobs/{jobId:guid}/apply")]
    [Authorize(Roles = "JobSeeker")]
    public async Task<ActionResult<ApplicationDetailDto>> Apply(Guid jobId, [FromBody] ApplyForJobRequest request, CancellationToken ct)
    {
        var result = await _applicationService.ApplyAsync(User.GetUserId(), jobId, request, ct);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpGet("lookups/categories")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<LookupItemDto>>> GetCategories(CancellationToken ct)
        => Ok(await _jobService.GetCategoriesAsync(ct));

    [HttpGet("lookups/locations")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<LookupItemDto>>> GetLocations(CancellationToken ct)
        => Ok(await _jobService.GetLocationsAsync(ct));

    [HttpGet("lookups/job-types")]
    [AllowAnonymous]
    public ActionResult<IReadOnlyList<JobTypeItemDto>> GetJobTypes()
        => Ok(_jobService.GetJobTypes());
}
