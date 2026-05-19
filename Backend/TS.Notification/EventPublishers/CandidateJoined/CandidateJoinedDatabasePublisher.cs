using TS.App.Interfaces.Notifications;
using TS.App.RequestLogic.Events;
using TS.App.Shared.DTOs.Notifications;
using TS.App.Shared.Events;
using TS.Domain.NotificationsDomain.Enums;
using TS.Notification.EventPublishers.DTOs;
using TS.Notification.Interfaces;
using TS.Notification.Models;

namespace TS.Notification.EventPublishers.CandidateJoined;

public class CandidateJoinedDatabasePublisher(
    IEventPublisher inner,
    INotificationQueue notificationQueue) : IEventPublisher
{
    private PublishData<CandidateJoinedEvent> GetPublishData(BaseEvent @event)
    {
        if (@event is CandidateJoinedEvent candidateJoinedEvent)
        {
            return new PublishData<CandidateJoinedEvent>(candidateJoinedEvent);
        }
        return new PublishData<CandidateJoinedEvent>(null);
    }

    public async Task PublishAsync(BaseEvent @event, CancellationToken ct)
    {
        var candidateJoinedEvent = GetPublishData(@event).Event;
        if (candidateJoinedEvent is null)
        {
            await inner.PublishAsync(@event, ct);
            return;
        }
        
        var databaseNotification = new DatabaseNotification
        {
            Type = TaxiShareNotificationType.CandidateJoined,
            Published = true,
            PlannedAt = DateTime.UtcNow,
            EntityId = candidateJoinedEvent.Request.Id,
            UserId = candidateJoinedEvent.Request.LeaderId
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