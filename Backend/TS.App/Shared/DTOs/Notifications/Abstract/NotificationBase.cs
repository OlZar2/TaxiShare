namespace TS.App.Shared.DTOs.Notifications.Abstract;

public abstract class NotificationBase
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}