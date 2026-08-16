namespace IssueTrackerApi.Models.Entities;

public class Attachment
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public int IssueId { get; set; }
    public Issue Issue { get; set; } = null!;
}
