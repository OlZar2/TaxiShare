using TS.App.UserLogic.DTOs;
using TS.App.WebPushSubscriptionsLogic.DTOs;

namespace TS.App.UserLogic.Interfaces;

public interface IUserService
{
    Task<UserAdminListItem[]> GetPaginatedUsersForAdminAsync(int page, string? searchString, CancellationToken ct);

    Task BlockUserAsync(Guid userId, string message, CancellationToken ct);

    Task UnblockUserAsync(Guid userId, CancellationToken ct);

    Task AddWebPushSubscription(Guid userId, WebPushSubscriptionData subscriptionData, CancellationToken ct);

    Task<WebPushSubscriptionData[]> GetActiveWebPushSubscriptionsByUserIdAsync(Guid userId, CancellationToken ct);

    Task DeactivateWebPushSubscriptionAsync(string endpoint, CancellationToken ct);

    Task UpdateUserMainInfoAsync(
        Guid userId,
        Guid currentUserId,
        UpdateUserMainInfoDto updateUserMainInfoDto,
        CancellationToken ct);

    Task UpdateUserAvatarAsync(
        Guid userId,
        Guid currentUserId,
        UpdateUserAvatarDto updateUserAvatarDto,
        CancellationToken ct);

    Task<UserCommonInfo> GetUserInfoAsync(Guid userId, CancellationToken ct);
}