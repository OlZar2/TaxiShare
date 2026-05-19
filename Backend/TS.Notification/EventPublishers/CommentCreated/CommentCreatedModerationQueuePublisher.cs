using TS.App.Interfaces.Notifications;
using TS.App.RequestLogic.Events;
using TS.App.Shared.Events;
using TS.Notification.EventPublishers.DTOs;
using TS.Notification.Interfaces;
using TS.Notification.Models;

namespace TS.Notification.EventPublishers.CommentCreated;

public class CommentCreatedModerationQueuePublisher(
    IEventPublisher inner,
    IModerationQueue moderationQueue) : IEventPublisher
{
    private PublishData<RateToCheckConsistencyCreatedEvent> GetPublishData(BaseEvent @event)
    {
        if (@event is RateToCheckConsistencyCreatedEvent rateToCheckConsistencyCreatedEvent)
        {
            return new PublishData<RateToCheckConsistencyCreatedEvent>(rateToCheckConsistencyCreatedEvent);
        }
        return new PublishData<RateToCheckConsistencyCreatedEvent>(null);
    }
    
    public async Task PublishAsync(BaseEvent @event, CancellationToken ct)
    {
        var rateToCheckConsistencyCreatedEvent = GetPublishData(@event).Event;
        if (rateToCheckConsistencyCreatedEvent is null)
        {
            await inner.PublishAsync(@event, ct);
            return;
        }

        var moderationJob = new ModerationJob
        {
            RateId = rateToCheckConsistencyCreatedEvent.RateId,
            RequestId = rateToCheckConsistencyCreatedEvent.RequestId,
            CommentVersion = rateToCheckConsistencyCreatedEvent.Version,
            Text = rateToCheckConsistencyCreatedEvent.Text,
            Rate = rateToCheckConsistencyCreatedEvent.Rate,
        };
        
        moderationQueue.Enqueue(moderationJob);
        await inner.PublishAsync(@event, ct);
    }
}