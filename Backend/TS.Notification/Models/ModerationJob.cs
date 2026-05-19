namespace TS.Notification.Models;

public class ModerationJob
{
    public Guid RateId { get; set; }
    public Guid RequestId { get; set; }
    public int Rate { get; set; }
    public int CommentVersion { get; set; }
    public string? Text { get; set; }
}