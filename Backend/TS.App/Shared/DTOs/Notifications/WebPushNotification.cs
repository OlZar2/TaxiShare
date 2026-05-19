using TS.App.Shared.DTOs.Notifications.Abstract;

namespace TS.App.Shared.DTOs.Notifications;

public class WebPushNotification : NotificationBase
{
    public required string Endpoint { get; set; }
    public required string P256dh { get; set; }
    public required string Auth { get; set; }
    public required WebPushPayload Payload { get; set; }
}