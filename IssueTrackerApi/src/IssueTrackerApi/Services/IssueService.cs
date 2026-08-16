using IssueTrackerApi.DTOs.Issues;
using IssueTrackerApi.Helpers;
using IssueTrackerApi.Models.Entities;
using IssueTrackerApi.Models.Enums;
using IssueTrackerApi.Repositories;

namespace IssueTrackerApi.Services;

public interface IIssueService
{
    Task<PagedResult<IssueDto>> GetIssuesAsync(IssueQueryParams query);
    Task<IssueDto> GetIssueByIdAsync(int id);
    Task<IssueDto> CreateIssueAsync(CreateIssueDto dto, int reporterId);
    Task<IssueDto> UpdateIssueAsync(int id, UpdateIssueDto dto, int requestingUserId, UserRole requestingUserRole);
    Task<IssueDto> ChangeStatusAsync(int id, IssueStatus status, UserRole requestingUserRole);
    Task<IssueDto> AssignIssueAsync(int id, int assigneeId, UserRole requestingUserRole);
    Task DeleteIssueAsync(int id, UserRole requestingUserRole);
}

public class IssueService : IIssueService
{
    private readonly IIssueRepository _issueRepository;
    private readonly ICacheService _cache;
    private const string CacheKeyPrefix = "issue:";
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(10);

    public IssueService(IIssueRepository issueRepository, ICacheService cache)
    {
        _issueRepository = issueRepository;
        _cache = cache;
    }

    public async Task<PagedResult<IssueDto>> GetIssuesAsync(IssueQueryParams query)
    {
        // List endpoints have too many filter/page permutations to cache
        // effectively — only single-issue GETs are cached below. This is a
        // deliberate trade-off, worth mentioning in an interview.
        var (items, totalCount) = await _issueRepository.GetIssuesAsync(query);

        return new PagedResult<IssueDto>
        {
            Items = items.Select(MapToDto).ToList(),
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<IssueDto> GetIssueByIdAsync(int id)
    {
        var cacheKey = $"{CacheKeyPrefix}{id}";
        var cached = await _cache.GetAsync<IssueDto>(cacheKey);
        if (cached is not null)
            return cached;

        var issue = await _issueRepository.GetIssueWithDetailsAsync(id)
            ?? throw new NotFoundException($"Issue {id} was not found.");

        var dto = MapToDto(issue);
        await _cache.SetAsync(cacheKey, dto, CacheTtl);
        return dto;
    }

    public async Task<IssueDto> CreateIssueAsync(CreateIssueDto dto, int reporterId)
    {
        var issue = new Issue
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            ReporterId = reporterId,
            Status = IssueStatus.Open
        };

        await _issueRepository.AddAsync(issue);
        await _issueRepository.SaveChangesAsync();

        var created = await _issueRepository.GetIssueWithDetailsAsync(issue.Id);
        return MapToDto(created!);
    }

    public async Task<IssueDto> UpdateIssueAsync(int id, UpdateIssueDto dto, int requestingUserId, UserRole requestingUserRole)
    {
        var issue = await _issueRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Issue {id} was not found.");

        // Only the original reporter, the assignee, or an Admin may edit an issue.
        if (issue.ReporterId != requestingUserId && issue.AssigneeId != requestingUserId && requestingUserRole != UserRole.Admin)
            throw new ForbiddenException("You do not have permission to edit this issue.");

        if (dto.Title is not null) issue.Title = dto.Title;
        if (dto.Description is not null) issue.Description = dto.Description;
        if (dto.Priority is not null) issue.Priority = dto.Priority.Value;

        _issueRepository.Update(issue);
        await _issueRepository.SaveChangesAsync();
        await _cache.RemoveAsync($"{CacheKeyPrefix}{id}"); // invalidate stale cache entry on write

        var updated = await _issueRepository.GetIssueWithDetailsAsync(id);
        return MapToDto(updated!);
    }

    public async Task<IssueDto> ChangeStatusAsync(int id, IssueStatus status, UserRole requestingUserRole)
    {
        // Business rule: Reporters can open issues but only Developers/Admins move them through the workflow.
        if (requestingUserRole == UserRole.Reporter)
            throw new ForbiddenException("Reporters cannot change issue status.");

        var issue = await _issueRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Issue {id} was not found.");

        issue.Status = status;

        _issueRepository.Update(issue);
        await _issueRepository.SaveChangesAsync();
        await _cache.RemoveAsync($"{CacheKeyPrefix}{id}");

        var updated = await _issueRepository.GetIssueWithDetailsAsync(id);
        return MapToDto(updated!);
    }

    public async Task<IssueDto> AssignIssueAsync(int id, int assigneeId, UserRole requestingUserRole)
    {
        if (requestingUserRole == UserRole.Reporter)
            throw new ForbiddenException("Reporters cannot assign issues.");

        var issue = await _issueRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Issue {id} was not found.");

        issue.AssigneeId = assigneeId;

        _issueRepository.Update(issue);
        await _issueRepository.SaveChangesAsync();
        await _cache.RemoveAsync($"{CacheKeyPrefix}{id}");

        var updated = await _issueRepository.GetIssueWithDetailsAsync(id);
        return MapToDto(updated!);
    }

    public async Task DeleteIssueAsync(int id, UserRole requestingUserRole)
    {
        if (requestingUserRole != UserRole.Admin)
            throw new ForbiddenException("Only Admins can delete issues.");

        var issue = await _issueRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Issue {id} was not found.");

        _issueRepository.Remove(issue);
        await _issueRepository.SaveChangesAsync();
        await _cache.RemoveAsync($"{CacheKeyPrefix}{id}");
    }

    private static IssueDto MapToDto(Issue issue) => new()
    {
        Id = issue.Id,
        Title = issue.Title,
        Description = issue.Description,
        Status = issue.Status.ToString(),
        Priority = issue.Priority.ToString(),
        CreatedAt = issue.CreatedAt,
        UpdatedAt = issue.UpdatedAt,
        ReporterUsername = issue.Reporter?.Username ?? string.Empty,
        AssigneeUsername = issue.Assignee?.Username,
        CommentCount = issue.Comments?.Count ?? 0
    };
}
