namespace IssueTrackerApi.Models.Entities;

public class Comment
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int IssueId { get; set; }
    public Issue Issue { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
