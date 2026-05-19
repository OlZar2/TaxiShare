using TS.App.Interfaces.Notifications;
using TS.App.RequestLogic.Events;
using TS.App.Shared.DTOs.Notifications;
using TS.App.Shared.Events;
using TS.Domain.NotificationsDomain.Enums;
using TS.Notification.EventPublishers.DTOs;
using TS.Notification.Interfaces;
using TS.Notification.Models;

namespace TS.Notification.EventPublishers.DriverLeft;

public class DriverLeftDatabaseEventPublisher(
    IEventPublisher inner,
    INotificationQueue notificationQueue) : IEventPublisher
{
    private PublishData<DriverLeftEvent> GetPublishData(BaseEvent @event)
    {
        if (@event is DriverLeftEvent driverLeftEvent)
        {
            return new PublishData<DriverLeftEvent>(driverLeftEvent);
        }
        return new PublishData<DriverLeftEvent>(null);
    }
    
    public async Task PublishAsync(BaseEvent @event, CancellationToken ct)
    {
        var driverLeftEvent = GetPublishData(@event).Event;
        if (driverLeftEvent is null)
        {
            await inner.PublishAsync(@event, ct);
            return;
        }
        
        var databaseNotification = new DatabaseNotification
        {
            Type = TaxiShareNotificationType.DriverLeft,
            Published = true,
            PlannedAt = DateTime.UtcNow,
            EntityId = driverLeftEvent.Request.Id,
            UserId = driverLeftEvent.Request.LeaderId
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