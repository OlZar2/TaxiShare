using TS.App.Interfaces.Notifications;
using TS.App.RequestLogic.Events;
using TS.App.Shared.DTOs.Notifications;
using TS.App.Shared.Events;
using TS.Domain.NotificationsDomain.Enums;
using TS.Notification.EventPublishers.DTOs;
using TS.Notification.Interfaces;
using TS.Notification.Models;

namespace TS.Notification.EventPublishers.LeaderChanged;

public class LeaderChangedDatabaseEventPublisher(
    IEventPublisher inner,
    INotificationQueue notificationQueue) : IEventPublisher
{
    private PublishData<LeaderChangedEvent> GetPublishData(BaseEvent @event)
    {
        if (@event is LeaderChangedEvent leaderChangedEvent)
        {
            return new PublishData<LeaderChangedEvent>(leaderChangedEvent);
        }
        return new PublishData<LeaderChangedEvent>(null);
    }
    
    public async Task PublishAsync(BaseEvent @event, CancellationToken ct)
    {
        var leaderChangedEvent = GetPublishData(@event).Event;
        if (leaderChangedEvent is null)
        {
            await inner.PublishAsync(@event, ct);
            return;
        }
        
        var databaseNotification = new DatabaseNotification
        {
            Type = TaxiShareNotificationType.LeaderChanged,
            Published = true,
            PlannedAt = DateTime.UtcNow,
            EntityId = leaderChangedEvent.Request.Id,
            UserId = leaderChangedEvent.Request.LeaderId
        };
            
        var notificationJob = new NotificationJob
        {
            Notification = databaseNotification,
            Attempt = 0
        };
        
        notificationQueue.Enqueue(notificationJob);
        await inner.PublishAsync(@event, ct);
    }
}