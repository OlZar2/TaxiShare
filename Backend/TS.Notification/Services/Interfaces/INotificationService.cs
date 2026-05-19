using TS.App.Shared.DTOs.Notifications;

namespace TS.Notification.Services.Interfaces;

public interface INotificationService
{
    Task<NotificationInfo[]> GetPublishedNotifications(Guid userId, CancellationToken ct);

    Task MarkPublishedAsRead(Guid userId, CancellationToken ct);

    Task MarkAsRead(Guid currentUserId, Guid notificationId, CancellationToken ct);
}