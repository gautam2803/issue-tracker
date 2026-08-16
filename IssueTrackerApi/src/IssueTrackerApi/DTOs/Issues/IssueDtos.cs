using System.ComponentModel.DataAnnotations;
using IssueTrackerApi.Models.Enums;

namespace IssueTrackerApi.DTOs.Issues;

public class IssueDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string ReporterUsername { get; set; } = string.Empty;
    public string? AssigneeUsername { get; set; }
    public int CommentCount { get; set; }
}

public class CreateIssueDto
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    public IssuePriority Priority { get; set; } = IssuePriority.Medium;
}

public class UpdateIssueDto
{
    [MaxLength(200)]
    public string? Title { get; set; }

    [MaxLength(4000)]
    public string? Description { get; set; }

    public IssuePriority? Priority { get; set; }
}

public class ChangeStatusDto
{
    [Required]
    public IssueStatus Status { get; set; }
}

public class AssignIssueDto
{
    [Required]
    public int AssigneeId { get; set; }
}

public class IssueQueryParams
{
    public IssueStatus? Status { get; set; }
    public IssuePriority? Priority { get; set; }
    public int? AssigneeId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
