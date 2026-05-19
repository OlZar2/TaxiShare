using TS.App.Shared.DTOs.Notifications;

namespace TS.App.Interfaces.WebPush;

public interface IWebPushSender
{
    Task SendAsync(WebPushNotification webPushNotification, CancellationToken ct);
}