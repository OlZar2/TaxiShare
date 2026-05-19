using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TS.App.Shared.Exceptions;
using TS.Notification.Interfaces;
using TS.Notification.Options;

namespace TS.Notification.Workers;

public class NotificationWorker(
    INotificationQueue notificationQueue,
    IServiceScopeFactory scopeFactory,
    IOptions<NotificationWorkerOptions> notificationWorkerOptions,
    ILogger<NotificationWorker> logger) : BackgroundService
{
    private readonly NotificationWorkerOptions _notificationWorkerOptions = notificationWorkerOptions.Value;
    
    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            using var scope = scopeFactory.CreateScope();
            var handlersChain = scope.ServiceProvider.GetRequiredService<INotificationHandler>();
            
            if (!notificationQueue.TryDequeue(out var job) || job is null)
            {
                await Task.Delay(_notificationWorkerOptions.PollDelayMs, cancellationToken);
                continue;
            }

            try
            {
                await handlersChain.HandleAsync(job.Notification, cancellationToken);
            }
            catch (SendingException ex) when (!cancellationToken.IsCancellationRequested)
            {
                var nextAttempt = job.Attempt + 1;

                logger.LogWarning(ex,
                    "Failed to send notification (Id={Id}, Attempt={Attempt}/{Max})",
                    job.Notification.Id, nextAttempt, _notificationWorkerOptions.MaxAttempts);

                if (nextAttempt >= _notificationWorkerOptions.MaxAttempts)
                {
                    logger.LogError("Notification failed after max attempts (Id={Id})", job.Notification.Id);
                    continue;
                }

                job.Attempt = nextAttempt;
                notificationQueue.Enqueue(job);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while processing notification");
            }
            finally
            {
                await Task.Delay(100, cancellationToken);
            }
        }
    }
}