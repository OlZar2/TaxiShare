using TS.App.Interfaces.Notifications;
using TS.App.Shared.Events;

namespace TS.Notification.EventPublishers.Abstract;

public abstract class BaseEventPublisher<T> : IEventPublisher where T : BaseEvent
{
    protected bool CanPublish(BaseEvent @event) => @event is T;

    public abstract Task PublishAsync(BaseEvent @event, CancellationToken ct);
}