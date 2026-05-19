using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TS.App.Interfaces.QueryServices;
using TS.App.Interfaces.Repositories;
using TS.Notification.Options;

namespace TS.Notification.Workers;

public class PublishNotificationsWorker(
    IOptions<PublishNotificationsWorkerOptions> availableRateWorkerOptions,
    IServiceScopeFactory scopeFactory,
    ILogger<PublishNotificationsWorker> logger
    ) : BackgroundService
{
    private readonly PublishNotificationsWorkerOptions _publishNotificationsWorkerOptions = availableRateWorkerOptions.Value;
    
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var repo = scope.ServiceProvider.GetRequiredService<ITaxiShareNotificationRepository>();
                var queryService = scope.ServiceProvider.GetRequiredService<IRequestQueryService>();

                var notifications = await repo.GetReadyToProcessAsync(ct);

                if (notifications.Length == 0)
                {
                    await Task.Delay(TimeSpan.FromMilliseconds(_publishNotificationsWorkerOptions.PollDelayMs), ct);
                    continue;
                }

                foreach (var notification in notifications)
                {
                    try
                    {
                        notification.Process();

                        var ratingInfo = await queryService.GetRequestRatingInfoAsync(
                            notification.EntityId,
                            notification.UserId,
                            ct);

                        // - 1 т.к. себя не оцениваем
                        var allParticipantsRated =
                            ratingInfo.RatesToParticipantsCount >=
                            ratingInfo.ParticipantsWithLeaderExceptSelfCount - 1;

                        if (ratingInfo.IsUserInRequest && !allParticipantsRated)
                        {
                            notification.Publish();
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Ошибка при обработке notificationId={NotificationId}", notification.Id);
                    }
                }

                await repo.SaveChangesAsync(ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка в воркере");

                await Task.Delay(TimeSpan.FromMilliseconds(_publishNotificationsWorkerOptions.PollDelayMs), ct);
            }
            finally
            {
                await Task.Delay(100, ct);
            }
        }
    }
}