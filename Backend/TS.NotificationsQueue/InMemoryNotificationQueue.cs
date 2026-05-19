using System.Collections.Concurrent;
using TS.Notification.Interfaces;
using TS.Notification.Models;

namespace TS.NotificationsQueue;

public class InMemoryNotificationQueue : INotificationQueue
{
    private readonly ConcurrentQueue<NotificationJob> _queue = new();
    
    public void Enqueue(NotificationJob job) => _queue.Enqueue(job);
    public bool TryDequeue(out NotificationJob? job) => _queue.TryDequeue(out job);
}