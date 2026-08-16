using System.ComponentModel.DataAnnotations;

namespace IssueTrackerApi.DTOs.Comments;

public class CommentDto
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string Username { get; set; } = string.Empty;
}

public class CreateCommentDto
{
    [Required, MaxLength(2000)]
    public string Content { get; set; } = string.Empty;
}
