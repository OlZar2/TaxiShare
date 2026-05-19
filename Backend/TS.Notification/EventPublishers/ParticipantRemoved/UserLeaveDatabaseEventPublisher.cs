using TS.App.Interfaces.Notifications;
using TS.App.RequestLogic.Events;
using TS.App.Shared.DTOs.Notifications;
using TS.App.Shared.Events;
using TS.Domain.NotificationsDomain.Enums;
using TS.Notification.EventPublishers.DTOs;
using TS.Notification.Interfaces;
using TS.Notification.Models;

namespace TS.Notification.EventPublishers.ParticipantRemoved;

public class UserLeaveDatabaseEventPublisher(
    IEventPublisher inner,
    INotificationQueue notificationQueue) : IEventPublisher
{
    private PublishData<ParticipantRemovedEvent> GetPublishData(BaseEvent @event)
    {
        if (@event is not ParticipantRemovedEvent participantRemovedEvent 
            || participantRemovedEvent.CurrentUserId == participantRemovedEvent.Request.LeaderId
            || participantRemovedEvent.RemovedUser.Id == participantRemovedEvent.Request.LeaderId)
        {
            return new PublishData<ParticipantRemovedEvent>(null);
        }

        return new PublishData<ParticipantRemovedEvent>(participantRemovedEvent);
    }

    public async Task PublishAsync(BaseEvent @event, CancellationToken ct)
    {
        var participantRemovedEvent = GetPublishData(@event).Event;
        if (participantRemovedEvent is null)
        {
            await inner.PublishAsync(@event, ct);
            return;
        }
        
        var databaseNotification = new DatabaseNotification
        {
            Type = TaxiShareNotificationType.UserLeave,
            Published = true,
            PlannedAt = DateTime.UtcNow,
            EntityId = participantRemovedEvent.Request.Id,
            UserId = participantRemovedEvent.Request.LeaderId,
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