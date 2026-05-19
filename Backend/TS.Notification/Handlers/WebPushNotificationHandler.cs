using TS.App.Interfaces.WebPush;
using TS.App.Shared.DTOs.Notifications;
using TS.App.Shared.DTOs.Notifications.Abstract;
using TS.Notification.Abstract;
using TS.Notification.Interfaces;

namespace TS.Notification.Handlers;

public class WebPushNotificationHandler(
    INotificationHandler inner,
    IWebPushSender webPushSender) : NotificationHandlerBase<WebPushNotification>
{
    public override async Task HandleAsync(NotificationBase notification, CancellationToken ct)
    {
        if (!CanHandle(notification))
        {
            await inner.HandleAsync(notification, ct);
            return;
        }
        
        var webPushNotification = (WebPushNotification)notification;
        await webPushSender.SendAsync(webPushNotification, ct);
    }
}