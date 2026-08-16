using IssueTrackerApi.Data;
using IssueTrackerApi.DTOs.Issues;
using IssueTrackerApi.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace IssueTrackerApi.Repositories;

public class IssueRepository : GenericRepository<Issue>, IIssueRepository
{
    public IssueRepository(AppDbContext context) : base(context) { }

    public async Task<(List<Issue> Items, int TotalCount)> GetIssuesAsync(IssueQueryParams query)
    {
        // AsNoTracking: this is a read-only listing endpoint, no need for EF Core
        // to track these entities for later SaveChanges — cuts memory/CPU overhead.
        var q = _dbSet.AsNoTracking()
            .Include(i => i.Reporter)
            .Include(i => i.Assignee)
            .Include(i => i.Comments)
            .AsQueryable();

        if (query.Status.HasValue)
            q = q.Where(i => i.Status == query.Status.Value);

        if (query.Priority.HasValue)
            q = q.Where(i => i.Priority == query.Priority.Value);

        if (query.AssigneeId.HasValue)
            q = q.Where(i => i.AssigneeId == query.AssigneeId.Value);

        var totalCount = await q.CountAsync();

        var items = await q
            .OrderByDescending(i => i.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<Issue?> GetIssueWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(i => i.Reporter)
            .Include(i => i.Assignee)
            .Include(i => i.Comments).ThenInclude(c => c.User)
            .Include(i => i.Attachments)
            .FirstOrDefaultAsync(i => i.Id == id);
    }
}
