namespace TS.Notification.EventPublishers.Shared.Options;

public class BaseNotificationContentOptions
{
    public WebPushContentOptions? WebPushContentOptions { get; init; }
    public TelegramContentOptions? TelegramContentOptions { get; init; }
}