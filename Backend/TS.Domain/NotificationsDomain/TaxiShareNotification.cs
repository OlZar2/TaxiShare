using TS.Domain.NotificationsDomain.Enums;
using TS.Domain.Shared.Abstractions;

namespace TS.Domain.NotificationsDomain;

public class TaxiShareNotification : Entity
{
    public Guid UserId { get; private set; }
    public bool IsRead { get; private set; } = false;
    public Guid EntityId { get; private set; }
    public TaxiShareNotificationType Type { get; private set; }
    public DateTime? PlannedAt { get; private set; }
    public bool IsProcessed { get; private set; } = false;
    public bool Published { get; private set; }
    public DateTime? PublishedAt { get; private set; }

    private TaxiShareNotification(
        Guid userId,
        TaxiShareNotificationType type,
        Guid entityId,
        DateTime? plannedAt,
        bool published,
        DateTime? publishedAt,
        Guid? id = null) : base(id ?? Guid.NewGuid())
    {
        UserId = userId;
        Type = type;
        Published = published;
        EntityId = entityId;
        PlannedAt = plannedAt;
        PublishedAt = publishedAt;
    }

    public static TaxiShareNotification Create(
        Guid userId,
        TaxiShareNotificationType type,
        Guid entityId,
        bool published,
        DateTime? plannedAt,
        Guid? id = null)
    {
        DateTime? publishedAt = published ? DateTime.UtcNow : null;
        
        return new TaxiShareNotification(
            userId: userId,
            type: type,
            entityId: entityId,
            plannedAt: plannedAt,
            published: published,
            publishedAt: publishedAt,
            id: id);
    }
    
    public void Process()
    {
        IsProcessed = true;
    }
    
    public void Publish()
    {
        Published = true;
        PublishedAt = DateTime.UtcNow;
    }
    
    public void Read()
    {
        IsRead = true;
    }
    
    // EF
    private TaxiShareNotification(){}
}