using Microsoft.Extensions.Options;
using TS.App.Interfaces.Notifications;
using TS.App.RequestLogic.Events;
using TS.App.Shared.DTOs.Notifications;
using TS.App.Shared.Events;
using TS.Domain.NotificationsDomain.Enums;
using TS.Notification.EventPublishers.DTOs;
using TS.Notification.Interfaces;
using TS.Notification.Models;
using TS.Notification.Options;

namespace TS.Notification.EventPublishers.UserJoined;

public class UserJoinedWebSocketEventPublisher(
    IEventPublisher inner,
    INotificationQueue notificationQueue) : IEventPublisher
{
    private PublishData<UserJoinedEvent> GetPublishData(BaseEvent @event)
    {
        if (@event is UserJoinedEvent userJoinedEvent)
        {
            return new PublishData<UserJoinedEvent>(userJoinedEvent);
        }
        return new PublishData<UserJoinedEvent>(null);
    }
    
    public async Task PublishAsync(BaseEvent @event, CancellationToken ct)
    {
        var userJoinedEvent = GetPublishData(@event).Event;
        if (userJoinedEvent is null)
        {
            await inner.PublishAsync(@event, ct);
            return;
        }
        
        var userJoinedDatabaseNotification = new WebSocketNotification
        {
            Type = TaxiShareNotificationType.UserJoined,
            EntityId = userJoinedEvent.Request.Id,
            UserId = userJoinedEvent.Request.LeaderId,
        };
        
        var userJoinedNotificationJob = new NotificationJob  
        {
            Notification = userJoinedDatabaseNotification,
            Attempt = 0
        };
        
        notificationQueue.Enqueue(userJoinedNotificationJob);
        
        await inner.PublishAsync(@event, ct);
    }
}