using TS.Domain.NotificationsDomain;

namespace TS.App.Interfaces.Repositories;

public interface ITaxiShareNotificationRepository
{
    Task AddAsync(TaxiShareNotification notification, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
    Task<TaxiShareNotification[]> GetReadyToProcessAsync(CancellationToken ct);
    Task MarkAllPublishedAsReadByUserId(Guid userId, CancellationToken ct);
    Task<TaxiShareNotification> GetByIdAsync(Guid notificationId, CancellationToken ct);
}