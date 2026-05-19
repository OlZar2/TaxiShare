using TS.App.Shared.DTOs.Notifications.Abstract;

namespace TS.App.Shared.DTOs.Notifications;

public class TelegramNotification : NotificationBase
{
    public long ChatId { get; set; }
    public required string Text { get; set; }
}