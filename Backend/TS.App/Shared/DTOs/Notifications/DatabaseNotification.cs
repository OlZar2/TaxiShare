using TS.App.Shared.DTOs.Notifications.Abstract;
using TS.Domain.NotificationsDomain.Enums;

namespace TS.App.Shared.DTOs.Notifications;

public class DatabaseNotification : NotificationBase
{
    public TaxiShareNotificationType Type { get; init; }
    public Guid UserId { get; init; }
    public Guid EntityId { get; init; }
    public bool Published { get; init; }
    public DateTime PlannedAt { get; init; }
}