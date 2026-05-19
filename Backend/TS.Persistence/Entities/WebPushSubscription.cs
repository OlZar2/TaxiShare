namespace TS.Persistence.Entities;

public class WebPushSubscription
{
    public Guid Id { get; set; }
    
    public Guid UserId { get; set; }
    public string Endpoint { get; set; }
    public string P256dh { get; set; }
    public string Auth { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? LastUsedAtUtc { get; set; }

    public bool IsActive { get; set; } = true;
}