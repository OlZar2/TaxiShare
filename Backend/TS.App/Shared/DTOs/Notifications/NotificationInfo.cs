using TS.Domain.NotificationsDomain.Enums;

namespace TS.App.Shared.DTOs.Notifications;

public class NotificationInfo
{
    public Guid Id { get; set; }
    public Guid EntityId { get; init; }
    public bool IsRead { get; init; }
    public TaxiShareNotificationType Type { get; init; }
    public DateTime PublishedAt { get; init; }
}