using TS.Notification.EventPublishers.CandidateChosen.Options;
using TS.Notification.EventPublishers.CandidateJoined.Options;
using TS.Notification.EventPublishers.DriverLeft.Options;
using TS.Notification.EventPublishers.LeaderChanged.Options;
using TS.Notification.EventPublishers.ParticipantRemoved.Options;
using TS.Notification.EventPublishers.UserJoined.Options;

namespace TS.Notification.EventPublishers.Shared.Options;

public class NotificationsContentOptions
{
    public required LeaderChangedNotificationContentOptions LeaderChangedNotificationContentOptions { get; init; }
    public required CandidateChosenNotificationContentOptions CandidateChosenNotificationContentOptions { get; init; }
    public required CandidateJoinedNotificationContentOptions CandidateJoinedNotificationContentOptions { get; init; }
    public required DriverLeftNotificationContentOptions DriverLeftNotificationContentOptions { get; init; }
    public required ParticipantRemovedByLeaderNotificationContentOptions ParticipantRemovedByLeaderNotificationContentOptions { get; init; }
    public required UserLeaveNotificationContentOptions UserLeaveNotificationContentOptions { get; init; }
    public required UserJoinedNotificationContentOptions UserJoinedNotificationContentOptions { get; init; }
}