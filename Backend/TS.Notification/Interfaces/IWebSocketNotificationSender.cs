using TS.App.Shared.DTOs.Notifications;

namespace TS.Notification.Interfaces;

public interface IWebSocketNotificationSender
{
    Task SendToUserAsync(WebSocketNotification webSocketNotification, CancellationToken ct);
}