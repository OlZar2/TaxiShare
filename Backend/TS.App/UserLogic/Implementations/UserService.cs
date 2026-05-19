using TS.App.Interfaces.QueryServices;
using TS.App.Interfaces.Repositories;
using TS.App.UserLogic.DTOs;
using TS.App.UserLogic.Interfaces;
using TS.App.WebPushSubscriptionsLogic.DTOs;
using TS.Domain.Shared.Exceptions;
using TS.Domain.UserDomain;
using TS.Domain.UserDomain.Enums;
using TS.Domain.UserDomain.ValueObjects;

namespace TS.App.UserLogic.Implementations;

public class UserService(
    IUserRepository userRepository,
    IUserQueryService userQueryService,
    IUserBlocksRepository userBlocksRepository,
    IUserBlockQueryService userBlockQueryService,
    IImageRepository imageRepository,
    IWebPushSubscriptionsQueryService webPushSubscriptionsQuery,
    ICarModelQueryService carModelQueryService) : IUserService
{
    private const int PageSize = 100;
    
    public Task<UserAdminListItem[]> GetPaginatedUsersForAdminAsync(int page, string? searchString, CancellationToken ct)
        => userQueryService.GetPaginatedUsersForAdminAsync(page, PageSize, searchString, ct);

    public async Task BlockUserAsync(Guid userId, string message, CancellationToken ct)
    {
        var blockingUserRoles = await userQueryService.GetRolesAsync(userId, ct);

        if (blockingUserRoles.Contains(nameof(UserRoles.Admin)))
            throw new NotEnoughRightsException();
        
        var activeBlocksCount = await userBlockQueryService.GetActiveBlocksCountByUserId(userId, ct);
        if(activeBlocksCount > 0)
            throw new ConflictException("user is already blocked");
        
        var user = await userRepository.GetByIdAsync(userId, ct);
        
        var userBlock = UserBlock.Create(user, message);
        await userBlocksRepository.AddAsync(userBlock, ct);
    }
    
    public async Task UnblockUserAsync(Guid userId, CancellationToken ct)
    {
        var activeBlock = await userBlocksRepository.GetActiveForUserAsync(userId, ct);
        activeBlock.EndBlock();
        
        await userRepository.SaveChangesAsync(ct);
    }

    public async Task AddWebPushSubscription(Guid userId, WebPushSubscriptionData subscriptionData, CancellationToken ct)
    {
        var subscription = new WebPushSubscriptionData(
            Endpoint:subscriptionData.Endpoint,
            P256dh:subscriptionData.P256dh,
            Auth:subscriptionData.Auth
        );
        
        await webPushSubscriptionsQuery.CreateWebPushSubscriptionAsync(userId, subscription, ct);
    }

    public async Task DeactivateWebPushSubscriptionAsync(string endpoint, CancellationToken ct) =>
        await webPushSubscriptionsQuery.DeactivateWebPushSubscriptionAsync(endpoint, ct);

    public async Task<WebPushSubscriptionData[]> GetActiveWebPushSubscriptionsByUserIdAsync(Guid userId, CancellationToken ct)
        => await webPushSubscriptionsQuery.GetActiveWebPushSubscriptionsByUserIdAsync(userId, ct);

    public async Task UpdateUserMainInfoAsync(
        Guid userId,
        Guid currentUserId,
        UpdateUserMainInfoDto updateUserMainInfoDto,
        CancellationToken ct)
    {
        var fullName = FullName.Create(updateUserMainInfoDto.Name, updateUserMainInfoDto.Surname);
        var user = await userRepository.GetByIdAsync(userId, ct);
        var currentUser = await userRepository.GetByIdWithRoleAsync(currentUserId, ct);

        var isCurrentUserAdmin = currentUser.Roles.Select(r => r.Name).Contains(nameof(UserRoles.Admin));
        if (currentUser.Id != user.Id && !isCurrentUserAdmin)
        {
            throw new NotEnoughRightsException();
        }

        if (updateUserMainInfoDto.CarModelId is Guid carModelId)
        {
            var carModel = await carModelQueryService.GetById(carModelId, ct);
            user.ChangeCarModel(carModel);
        }
        else
        {
            user.ChangeCarModel(null);
        }
        
        user.ChangeFullName(fullName);
        
        await userRepository.SaveChangesAsync(ct);
    }

    public async Task UpdateUserAvatarAsync(
        Guid userId,
        Guid currentUserId,
        UpdateUserAvatarDto updateUserAvatarDto,
        CancellationToken ct)
    {
        var user = await userRepository.GetByIdWithImagesAsync(userId, ct);
        
        if (updateUserAvatarDto.ImageId is Guid imageId)
        { 
            var avatar = await imageRepository.GetByIdAsync(imageId, ct);
            user.ChangeImage(avatar);
        }
        else
        {
            user.ChangeImage(null);
        }

        await userRepository.SaveChangesAsync(ct);
    }

    public async Task<UserCommonInfo> GetUserInfoAsync(Guid userId, CancellationToken ct) =>
        await userQueryService.GetUserInfoAsync(userId, ct);
}