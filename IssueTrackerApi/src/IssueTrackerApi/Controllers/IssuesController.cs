using System.Security.Claims;
using IssueTrackerApi.DTOs.Issues;
using IssueTrackerApi.Models.Enums;
using IssueTrackerApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IssueTrackerApi.Controllers;

[ApiController]
[Route("api/issues")]
public class IssuesController : ControllerBase
{
    private readonly IIssueService _issueService;

    public IssuesController(IIssueService issueService)
    {
        _issueService = issueService;
    }

    // GET /api/issues?status=Open&priority=High&page=1&pageSize=20
    // Publicly readable — no [Authorize] — so the portfolio demo is easy to browse.
    [HttpGet]
    public async Task<IActionResult> GetIssues([FromQuery] IssueQueryParams query)
    {
        var result = await _issueService.GetIssuesAsync(query);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetIssue(int id)
    {
        var result = await _issueService.GetIssueByIdAsync(id);
        return Ok(result);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateIssue([FromBody] CreateIssueDto dto)
    {
        var userId = GetUserId();
        var result = await _issueService.CreateIssueAsync(dto, userId);
        return CreatedAtAction(nameof(GetIssue), new { id = result.Id }, result);
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateIssue(int id, [FromBody] UpdateIssueDto dto)
    {
        var result = await _issueService.UpdateIssueAsync(id, dto, GetUserId(), GetUserRole());
        return Ok(result);
    }

    // Only Developers and Admins can move an issue through its workflow —
    // enforced again in the service layer as defense-in-depth, but restricting
    // the role set here too keeps intent clear at the API boundary.
    [Authorize(Roles = "Developer,Admin")]
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] ChangeStatusDto dto)
    {
        var result = await _issueService.ChangeStatusAsync(id, dto.Status, GetUserRole());
        return Ok(result);
    }

    [Authorize(Roles = "Developer,Admin")]
    [HttpPatch("{id:int}/assign")]
    public async Task<IActionResult> AssignIssue(int id, [FromBody] AssignIssueDto dto)
    {
        var result = await _issueService.AssignIssueAsync(id, dto.AssigneeId, GetUserRole());
        return Ok(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteIssue(int id)
    {
        await _issueService.DeleteIssueAsync(id, GetUserRole());
        return NoContent();
    }

    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private UserRole GetUserRole() =>
        Enum.Parse<UserRole>(User.FindFirstValue(ClaimTypes.Role)!);
}
