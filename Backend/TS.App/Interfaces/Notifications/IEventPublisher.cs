using TS.App.Shared.Events;

namespace TS.App.Interfaces.Notifications;

public interface IEventPublisher
{
    public Task PublishAsync(BaseEvent @event, CancellationToken ct);
}