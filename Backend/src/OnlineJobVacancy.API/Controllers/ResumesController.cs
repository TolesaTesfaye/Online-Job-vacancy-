using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineJobVacancy.API.Extensions;
using OnlineJobVacancy.Application.Interfaces;

namespace OnlineJobVacancy.API.Controllers;

[ApiController]
[Route("api/resumes")]
[Authorize]
public class ResumesController : ControllerBase
{
    private readonly IResumeService _resumeService;

    public ResumesController(IResumeService resumeService)
    {
        _resumeService = resumeService;
    }

    /// <summary>Download a CV (owner seeker, employer viewing an application for their own vacancy, or admin).</summary>
    [HttpGet("{id:guid}/download")]
    public async Task<IActionResult> Download(Guid id, CancellationToken ct)
    {
        var (stream, contentType, fileName) = await _resumeService.DownloadAsync(User.GetUserId(), User.GetUserRole(), id, ct);
        return File(stream, contentType, fileName);
    }
}
