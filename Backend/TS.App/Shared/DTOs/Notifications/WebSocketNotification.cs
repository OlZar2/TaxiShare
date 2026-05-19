using TS.App.Shared.DTOs.Notifications.Abstract;
using TS.Domain.NotificationsDomain.Enums;

namespace TS.App.Shared.DTOs.Notifications;

public class WebSocketNotification : NotificationBase
{
    public Guid UserId { get; init; }
    public TaxiShareNotificationType Type { get; init; }
    public Guid EntityId { get; init; }
    public DateTime PublishedAt { get; set; }
}