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

public class UserJoinedDatabaseEventPublisher(
    IEventPublisher inner,
    INotificationQueue notificationQueue,
    IOptions<PlannedNotificationOptions> plannedNotificationOptions) : IEventPublisher
{
    private readonly PlannedNotificationOptions _plannedNotificationOptions = plannedNotificationOptions.Value;
    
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

        foreach (var timeRange in _plannedNotificationOptions.UnratedRequestPublishingTimeRangesMinutes)
        {
            var unratedRequestDatabaseNotification = new DatabaseNotification
            {
                Type = TaxiShareNotificationType.UnratedRequest,
                Published = false,
                PlannedAt = userJoinedEvent.Request.StartDate.AddMinutes(timeRange),
                EntityId = userJoinedEvent.Request.Id,
                UserId = userJoinedEvent.JoinedUser.Id,
            };
            
            var unratedRequestNotificationJob = new NotificationJob
            {
                Notification = unratedRequestDatabaseNotification,
                Attempt = 0
            };
            
            notificationQueue.Enqueue(unratedRequestNotificationJob);
        }
        
        var userJoinedDatabaseNotification = new DatabaseNotification
        {
            Type = TaxiShareNotificationType.UserJoined,
            Published = true,
            PlannedAt = DateTime.UtcNow,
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