using TS.App.Shared.Events;
using TS.Domain.RequestDomain;

namespace TS.App.RequestLogic.Events;

public class DriverLeftEvent : BaseEvent
{
    public required Request Request { get; init; }
}