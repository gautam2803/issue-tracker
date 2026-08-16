using IssueTrackerApi.DTOs.Issues;
using IssueTrackerApi.Models.Entities;

namespace IssueTrackerApi.Repositories;

public interface IIssueRepository : IGenericRepository<Issue>
{
    // Returns tracked-free (AsNoTracking) issues with Reporter/Assignee eagerly
    // loaded in a single query — avoids the classic N+1 problem.
    Task<(List<Issue> Items, int TotalCount)> GetIssuesAsync(IssueQueryParams query);
    Task<Issue?> GetIssueWithDetailsAsync(int id);
}
