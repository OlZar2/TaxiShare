namespace TS.App.Shared.DTOs.Notifications;

public class WebPushPayload
{
    public required string Title { get; set; }
    public required string Body { get; set; }
    public string? Url { get; set; }
}