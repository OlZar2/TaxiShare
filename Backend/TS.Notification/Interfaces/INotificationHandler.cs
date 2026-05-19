using TS.App.Shared.DTOs.Notifications.Abstract;

namespace TS.Notification.Interfaces;

public interface INotificationHandler
{
    bool CanHandle(NotificationBase notification);
    Task HandleAsync(NotificationBase notification, CancellationToken ct);
}