using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TS.App.Interfaces.AI;
using TS.App.Interfaces.QueryServices;
using TS.App.Interfaces.Repositories;
using TS.App.Shared.Exceptions;
using TS.Domain.RequestDomain.ValueObjects;
using TS.Notification.Interfaces;
using TS.Notification.Options;

namespace TS.Notification.Workers;

public class ModerationWorker(IModerationQueue moderationQueue,
    IServiceScopeFactory scopeFactory,
    IOptions<NotificationWorkerOptions> notificationWorkerOptions,
    ILogger<ModerationWorker> logger) : BackgroundService
{
    private readonly NotificationWorkerOptions _notificationWorkerOptions = notificationWorkerOptions.Value;
    
    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            using var scope = scopeFactory.CreateScope();
            var requestRateQueryService = 
                scope.ServiceProvider.GetRequiredService<IParticipantToParticipantRequestRateQueryService>();
            var requestRepository = 
                scope.ServiceProvider.GetRequiredService<IRequestRepository>();
            var commentForRatingChecker = 
                scope.ServiceProvider.GetRequiredService<ICommentForRatingChecker>();
            
            if (!moderationQueue.TryDequeue(out var job) || job is null)
            {
                await Task.Delay(_notificationWorkerOptions.PollDelayMs, cancellationToken);
                continue;
            }

            try
            {
                var rateForModerationInfo = await requestRateQueryService.GetRateForModerationInfo(
                    job.RateId,
                    cancellationToken);

                if (rateForModerationInfo?.Version != job.CommentVersion)
                {
                    continue;
                }

                var checkResult = await commentForRatingChecker.IsCommentEqualsBadRating(job.Text, cancellationToken);
                
                var request = await requestRepository.GetFullRequestByIdAsync(job.RequestId, cancellationToken);
                var rating = RatingVO.Create(job.Rate, job.Text);
                var uctNow = DateTime.UtcNow;
                request.RateParticipant(
                    rating: rating,
                    rateForModerationInfo.RatedId,
                    rateForModerationInfo.RaterId,
                    checkResult.IsConsistent,
                    uctNow);
    
                await requestRepository.UpdateAsync(request, cancellationToken);
            }
            catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogWarning(ex, "Failed to moderate rate (Id={Id})", job.RateId);
            }
            finally
            {
                await Task.Delay(100, cancellationToken);
            }
        }
    }
}