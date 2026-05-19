using TS.App.Interfaces.Repositories;
using TS.App.Shared.DTOs.Notifications;
using TS.App.Shared.DTOs.Notifications.Abstract;
using TS.Notification.Abstract;
using TS.Notification.Interfaces;

namespace TS.Notification.Handlers;

public class WebSocketNotificationHandler(
    INotificationHandler inner,
    IWebSocketNotificationSender webSocketNotificationSender) :
    NotificationHandlerBase<WebSocketNotification>
{
    public override async Task HandleAsync(NotificationBase notification, CancellationToken ct)
    {
        if (!CanHandle(notification))
        {
            await inner.HandleAsync(notification, ct);
            return;
        }
        
        var webSocketNotification = (WebSocketNotification)notification;
        webSocketNotification.PublishedAt = DateTime.UtcNow;
        await webSocketNotificationSender.SendToUserAsync(webSocketNotification, ct);
    }
}