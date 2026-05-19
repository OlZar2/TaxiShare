using TS.App.Shared.Events;
using TS.Domain.RequestDomain;
using TS.Domain.UserDomain;

namespace TS.App.RequestLogic.Events;

public class ParticipantRemovedEvent : BaseEvent
{
    public required Request Request { get; init; }
    public required User RemovedUser { get; init; }
    public Guid CurrentUserId { get; init; }
}