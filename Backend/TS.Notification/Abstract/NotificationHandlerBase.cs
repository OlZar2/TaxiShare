using TS.App.Shared.DTOs.Notifications.Abstract;
using TS.Notification.Interfaces;

namespace TS.Notification.Abstract;

public abstract class NotificationHandlerBase<TNotification> : INotificationHandler where TNotification : NotificationBase
{
    public bool CanHandle(NotificationBase notification) => notification is TNotification;
    
    public abstract Task HandleAsync(NotificationBase notification, CancellationToken ct);
}