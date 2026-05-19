using TS.Notification.Models;

namespace TS.Notification.Interfaces;

public interface INotificationQueue
{
    void Enqueue(NotificationJob job);
    bool TryDequeue(out NotificationJob? job);
}