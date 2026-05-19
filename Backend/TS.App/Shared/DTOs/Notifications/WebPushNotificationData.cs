namespace TS.Notification.EventPublishers.DTOs;

public record WebPushNotificationData(string Endpoint, string P256dh, string Auth) { }