namespace TS.Notification.Options;

public class NotificationWorkerOptions
{
    public int MaxAttempts { get; init; }
    public int PollDelayMs { get; init; }
    public int BaseRetryDelayMs { get; init; }
}