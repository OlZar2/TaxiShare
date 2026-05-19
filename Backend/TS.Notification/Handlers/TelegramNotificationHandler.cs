using TS.App.Interfaces.Telegram;
using TS.App.Shared.DTOs.Notifications;
using TS.App.Shared.DTOs.Notifications.Abstract;
using TS.Notification.Abstract;

namespace TS.Notification.Handlers;

public class TelegramNotificationHandler(ITelegramSender telegramSender) : NotificationHandlerBase<TelegramNotification>
{
    public override async Task HandleAsync(NotificationBase notification, CancellationToken ct)
    {
        if (!CanHandle(notification))
        {
            return;
        }
        var telegramNotification = (TelegramNotification)notification;
        await telegramSender.SendAsync(telegramNotification.ChatId, telegramNotification.Text, ct);
    }
}