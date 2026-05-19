using TS.App.Interfaces.Notifications;
using TS.App.RequestLogic.Events;
using TS.App.Shared.DTOs.Notifications;
using TS.App.Shared.Events;
using TS.Domain.NotificationsDomain.Enums;
using TS.Notification.EventPublishers.DTOs;
using TS.Notification.Interfaces;
using TS.Notification.Models;

namespace TS.Notification.EventPublishers.CandidateChosen;

public class CandidateChosenDatabaseEventPublisher(
    IEventPublisher inner,
    INotificationQueue notificationQueue) : IEventPublisher
{
    private PublishData<CandidateChosenEvent> GetPublishData(BaseEvent @event)
    {
        if (@event is CandidateChosenEvent candidateChosenEvent)
        {
            return new PublishData<CandidateChosenEvent>(candidateChosenEvent);
        }
        return new PublishData<CandidateChosenEvent>(null);
    }
    
    public async Task PublishAsync(BaseEvent @event, CancellationToken ct)
    {
        var candidateChosenEvent = GetPublishData(@event).Event;
        if (candidateChosenEvent is null)
        {
            await inner.PublishAsync(@event, ct);
            return;
        }
        
        var databaseNotification = new DatabaseNotification
        {
            Type = TaxiShareNotificationType.CandidateChosen,
            Published = true,
            PlannedAt = DateTime.UtcNow,
            EntityId = candidateChosenEvent.Request.Id,
            UserId = candidateChosenEvent.Request.RequestDriverCandidates[0].DriverId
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