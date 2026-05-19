using TS.App.Shared.Events;
using TS.Domain.RequestDomain;
using TS.Domain.UserDomain;

namespace TS.App.RequestLogic.Events;

public class UserJoinedEvent : BaseEvent
{
    public required Request Request { get; init; }
    public required User JoinedUser { get; init; }
}