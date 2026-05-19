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

namespace TS.Notification.EventPublishers.RequestCreated;

public class RequestCreatedDatabaseEventPublisher(
    IEventPublisher inner,
    INotificationQueue notificationQueue,
    IOptions<PlannedNotificationOptions> plannedNotificationOptions) : IEventPublisher
{
    private readonly PlannedNotificationOptions _plannedNotificationOptions = plannedNotificationOptions.Value;
    
    private PublishData<RequestCreatedEvent> GetPublishData(BaseEvent @event)
    {
        if (@event is RequestCreatedEvent requestCreatedEvent)
        {
            return new PublishData<RequestCreatedEvent>(requestCreatedEvent);
        }
        return new PublishData<RequestCreatedEvent>(null);
    }

    public async Task PublishAsync(BaseEvent @event, CancellationToken ct)
    {
        var requestCreatedEvent = GetPublishData(@event).Event;
        if (requestCreatedEvent is null)
        {
            await inner.PublishAsync(@event, ct);
            return;
        }
        
        var requestCreatedNotification = (RequestCreatedEvent)@event;

        foreach (var timeRange in _plannedNotificationOptions.UnratedRequestPublishingTimeRangesMinutes)
        {
            var databaseNotification = new DatabaseNotification
            {
                Type = TaxiShareNotificationType.UnratedRequest,
                Published = false,
                PlannedAt = requestCreatedNotification.Request.StartDate.AddMinutes(timeRange),
                EntityId = requestCreatedNotification.Request.Id,
                UserId = requestCreatedNotification.Request.LeaderId
            };
            
            var notificationJob = new NotificationJob
            {
                Notification = databaseNotification,
                Attempt = 0
            };
            
            notificationQueue.Enqueue(notificationJob);
        }
        
        await inner.PublishAsync(@event, ct);
    }
}