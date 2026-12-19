using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineJobVacancy.API.Extensions;
using OnlineJobVacancy.Application.Common;
using OnlineJobVacancy.Application.DTOs;
using OnlineJobVacancy.Application.Interfaces;
using OnlineJobVacancy.Domain.Enums;

namespace OnlineJobVacancy.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<AdminDashboardDto>> GetDashboard(CancellationToken ct)
        => Ok(await _adminService.GetDashboardAsync(ct));

    /// <summary>List registered users with filtering and pagination (SRS US-01 AC-1).</summary>
    [HttpGet("users")]
    public async Task<ActionResult<PagedResult<AdminUserDto>>> GetUsers(
        [FromQuery] string? q,
        [FromQuery] UserRole? role,
        [FromQuery] bool? isActive,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
        => Ok(await _adminService.GetUsersAsync(q, role, isActive, page, pageSize, ct));

    /// <summary>Get account details for a single user (SRS US-01 AC-2).</summary>
    [HttpGet("users/{id:guid}")]
    public async Task<ActionResult<AdminUserDto>> GetUser(Guid id, CancellationToken ct)
        => Ok(await _adminService.GetUserByIdAsync(id, ct));

    /// <summary>Enable or disable a user account (SRS US-01 AC-3).</summary>
    [HttpPatch("users/{id:guid}/status")]
    public async Task<ActionResult<AdminUserDto>> UpdateUserStatus(
        Guid id,
        [FromBody] UpdateUserStatusRequest request,
        CancellationToken ct)
        => Ok(await _adminService.UpdateUserStatusAsync(User.GetUserId(), id, request.IsActive, ct));

    /// <summary>Monitor all published, expired, and removed job vacancies (SRS US-02 AC-1).</summary>
    [HttpGet("jobs")]
    public async Task<ActionResult<PagedResult<JobSummaryDto>>> GetJobs(
        [FromQuery] string? q,
        [FromQuery] bool? isActive,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
        => Ok(await _adminService.GetAllJobsAsync(q, isActive, page, pageSize, ct));

    /// <summary>Remove a policy-violating vacancy from public listings (SRS US-02 AC-2).</summary>
    [HttpDelete("jobs/{id:guid}")]
    public async Task<IActionResult> RemoveJob(Guid id, CancellationToken ct)
    {
        await _adminService.RemoveJobAsync(id, ct);
        return NoContent();
    }
}
