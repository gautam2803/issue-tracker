using IssueTrackerApi.Data;
using IssueTrackerApi.DTOs.Comments;
using IssueTrackerApi.Helpers;
using IssueTrackerApi.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace IssueTrackerApi.Services;

public interface ICommentService
{
    Task<List<CommentDto>> GetCommentsForIssueAsync(int issueId);
    Task<CommentDto> AddCommentAsync(int issueId, int userId, CreateCommentDto dto);
}

public class CommentService : ICommentService
{
    private readonly AppDbContext _context;
    private readonly ICacheService _cache;

    public CommentService(AppDbContext context, ICacheService cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<List<CommentDto>> GetCommentsForIssueAsync(int issueId)
    {
        return await _context.Comments
            .AsNoTracking()
            .Where(c => c.IssueId == issueId)
            .Include(c => c.User)
            .OrderBy(c => c.CreatedAt)
            .Select(c => new CommentDto
            {
                Id = c.Id,
                Content = c.Content,
                CreatedAt = c.CreatedAt,
                Username = c.User.Username
            })
            .ToListAsync();
    }

    public async Task<CommentDto> AddCommentAsync(int issueId, int userId, CreateCommentDto dto)
    {
        var issueExists = await _context.Issues.AnyAsync(i => i.Id == issueId);
        if (!issueExists)
            throw new NotFoundException($"Issue {issueId} was not found.");

        var comment = new Comment
        {
            IssueId = issueId,
            UserId = userId,
            Content = dto.Content
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        // Comment count is part of the cached issue DTO — invalidate so the
        // next GET reflects the new count instead of serving a stale value.
        await _cache.RemoveAsync($"issue:{issueId}");

        var user = await _context.Users.FindAsync(userId);
        return new CommentDto
        {
            Id = comment.Id,
            Content = comment.Content,
            CreatedAt = comment.CreatedAt,
            Username = user?.Username ?? string.Empty
        };
    }
}
