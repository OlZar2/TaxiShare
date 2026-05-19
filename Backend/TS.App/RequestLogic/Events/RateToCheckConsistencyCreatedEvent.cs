using TS.App.Shared.Events;

namespace TS.App.RequestLogic.Events;

public class RateToCheckConsistencyCreatedEvent : BaseEvent
{
    public Guid RateId { get; set; }
    public Guid RequestId { get; set; }
    public int Version { get; set; }
    public int Rate { get; set; }
    public string? Text { get; set; }
}