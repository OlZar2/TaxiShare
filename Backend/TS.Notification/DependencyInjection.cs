using Microsoft.Extensions.DependencyInjection;
using TS.App.Interfaces.Notifications;
using TS.Notification.EventPublishers.CandidateChosen;
using TS.Notification.EventPublishers.CandidateJoined;
using TS.Notification.EventPublishers.CommentCreated;
using TS.Notification.EventPublishers.DriverLeft;
using TS.Notification.EventPublishers.LeaderChanged;
using TS.Notification.EventPublishers.ParticipantRemoved;
using TS.Notification.EventPublishers.RequestCreated;
using TS.Notification.EventPublishers.UserJoined;
using TS.Notification.Handlers;
using TS.Notification.Interfaces;
using TS.Notification.Services.Implementations;
using TS.Notification.Services.Interfaces;
using TS.Notification.Workers;

namespace TS.Notification;

public static class DependencyInjection
{
    public static IServiceCollection AddNotification(this IServiceCollection services)
    {
        services.AddScoped<ParticipantRemovedByLeaderTelegramEventPublisher>();
        services.AddScoped<IEventPublisher>(sp =>
        {
            var firstDecorator = ActivatorUtilities.CreateInstance<LeaderChangedTelegramEventPublisher>(
                sp, sp.GetRequiredService<ParticipantRemovedByLeaderTelegramEventPublisher>());
            var secondDecorator = ActivatorUtilities.CreateInstance<LeaderChangedWebPushPublisher>(
                sp, firstDecorator);
            var thirdDecorator = ActivatorUtilities.CreateInstance<ParticipantRemovedByLeaderWebPushEventPublisher>(
                sp, secondDecorator);
            var fourthDecorator = ActivatorUtilities.CreateInstance<UserLeaveTelegramEventPublisher>(
                sp, thirdDecorator);
            var fifthDecorator = ActivatorUtilities.CreateInstance<UserLeaveWebPushEventPublisher>(
                sp, fourthDecorator);
            var sixthDecorator = ActivatorUtilities.CreateInstance<UserJoinedTelegramEventPublisher>(
                sp, fifthDecorator);
            var seventhDecorator = ActivatorUtilities.CreateInstance<UserJoinedWebPushEventPublisher>(
                sp, sixthDecorator);
            var eighthDecorator = ActivatorUtilities.CreateInstance<RequestCreatedDatabaseEventPublisher>(
                sp, seventhDecorator);
            var tenthDecorator = ActivatorUtilities.CreateInstance<UserJoinedDatabaseEventPublisher>(
                sp, eighthDecorator);
            var eleventhDecorator = ActivatorUtilities.CreateInstance<CandidateJoinedWebPushPublisher>(
                sp, tenthDecorator);
            var twelfthDecorator = ActivatorUtilities.CreateInstance<CandidateChosenWebPushEventPublisher>(
                sp, eleventhDecorator);
            var thirteenthDecorator = ActivatorUtilities.CreateInstance<DriverLeftWebPushEventPublisher>(
                sp, twelfthDecorator);
            var fourteenthDecorator = ActivatorUtilities.CreateInstance<CandidateChosenDatabaseEventPublisher>(
                sp, thirteenthDecorator);
            var fifteenthDecorator = ActivatorUtilities.CreateInstance<CandidateJoinedDatabasePublisher>(
                sp, fourteenthDecorator);
            var sixteenthDecorator = ActivatorUtilities.CreateInstance<DriverLeftDatabaseEventPublisher>(
                sp, fifteenthDecorator);
            var seventeenthDecorator = ActivatorUtilities.CreateInstance<LeaderChangedDatabaseEventPublisher>(
                sp, sixteenthDecorator);
            var eighteenthDecorator = ActivatorUtilities.CreateInstance<ParticipantRemovedByLeaderDatabaseEventPublisher>(
                sp, seventeenthDecorator);
            var twentiethDecorator = ActivatorUtilities.CreateInstance<UserLeaveDatabaseEventPublisher>(
                sp, eighteenthDecorator);
            var twentyFirstDecorator = ActivatorUtilities.CreateInstance<CandidateChosenWebSocketEventPublisher>(
                sp, twentiethDecorator);
            var twentySecondDecorator = ActivatorUtilities.CreateInstance<CandidateJoinedWebSocketEventPublisher>(
                sp, twentyFirstDecorator);
            var twentyThirdDecorator = ActivatorUtilities.CreateInstance<DriverLeftWebSocketEventPublisher>(
                sp, twentySecondDecorator);
            var twentyFourthDecorator = ActivatorUtilities.CreateInstance<LeaderChangedWebSocketEventPublisher>(
                sp, twentyThirdDecorator);
            var twentyFifthDecorator = ActivatorUtilities.CreateInstance<ParticipantRemovedWebSocketNotificationPublisher>(
                sp, twentyFourthDecorator);
            var twentySixthsDecorator = ActivatorUtilities.CreateInstance<UserLeaveWebSocketNotificationPublisher>(
                sp, twentyFifthDecorator);
            var twentySeventhDecorator = ActivatorUtilities.CreateInstance<UserJoinedWebSocketEventPublisher>(
                sp, twentySixthsDecorator);
            var twentyEighthDecorator = ActivatorUtilities.CreateInstance<CommentCreatedModerationQueuePublisher>(
                sp, twentySeventhDecorator);

            return twentyEighthDecorator;
        });
        
        services.AddScoped<TelegramNotificationHandler>();
        services.AddScoped<INotificationHandler>(sp =>
        {
            var firstDecorator = ActivatorUtilities.CreateInstance<WebPushNotificationHandler>(
                sp, sp.GetRequiredService<TelegramNotificationHandler>());
            var secondDecorator = ActivatorUtilities.CreateInstance<DatabaseNotificationHandler>(
                sp, firstDecorator);
            var thirdDecorator = ActivatorUtilities.CreateInstance<WebSocketNotificationHandler>(
                sp, secondDecorator);
            
            return thirdDecorator;
        });
        services.AddHostedService<NotificationWorker>();
        services.AddHostedService<PublishNotificationsWorker>();
        services.AddHostedService<ModerationWorker>();
        
        services.AddScoped<INotificationService, NotificationService>();
        
        return services;
    }
}