using System.Security.Claims;
using IssueTrackerApi.DTOs.Comments;
using IssueTrackerApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IssueTrackerApi.Controllers;

[ApiController]
[Route("api/issues/{issueId:int}/comments")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;

    public CommentsController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetComments(int issueId)
    {
        var comments = await _commentService.GetCommentsForIssueAsync(issueId);
        return Ok(comments);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> AddComment(int issueId, [FromBody] CreateCommentDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var comment = await _commentService.AddCommentAsync(issueId, userId, dto);
        return CreatedAtAction(nameof(GetComments), new { issueId }, comment);
    }
}
