using TS.Domain.UserDomain;
using TS.Domain.UserDomain.Enums;
using TS.Domain.UserDomain.ValueObjects;
using TS.IdentityServices.DTOs;
using TS.IdentityServices.Interfaces;
using TS.IdentityServices.Models;
using TS.IdentityServices.Services.UserLogic.Exceptions;
using TS.IdentityServices.Services.UserLogic.Interfaces;

namespace TS.IdentityServices.Services.UserLogic.Implementations;

public class IdentityUserService(
    IIdentityUserRepository userRepository,
    IIdentityRoleRepository roleRepository,
    IIdentityUserBlockQueryService userBlockQueryService,
    IIdentityExternalProvidersQueryService identityExternalProvidersQueryService) : IIdentityUserService
{
    public async Task<UserForClaim?> FindByExternalAsync(
        ProviderType provider,
        string providerKey,
        CancellationToken ct = default)
    {
        var user = await userRepository.GetByExternalProviderWithExternalLinksAndRolesAsync(provider, providerKey, ct);

        return user == null ? null : new UserForClaim
        {
            Id = user.Id,
            Roles = user.Roles.Select(role => role.Name).ToArray(),
        };
    }

    public async Task LinkAccountAsync(LinkAccountData linkAccountData, CancellationToken ct)
    {
        var isExternalProviderBusy = await identityExternalProvidersQueryService.IsExternalProviderBusy(
            linkAccountData.ProviderType,
            linkAccountData.ProviderKey,
            ct);
        
        if (isExternalProviderBusy)
        {
            throw new ExternalProviderNotFreeException(linkAccountData.ProviderType, linkAccountData.ProviderKey);
        }
        
        var user =
            await userRepository.GetUserWithExternalProvidersAsync(linkAccountData.CurrentUserId, ct);
        var externalIdentityLink = ExternalIdentityLink.Create(
            linkAccountData.ProviderType,
            linkAccountData.ProviderKey,
            linkAccountData.Link);
        
        user.AddExternalIdentityLink(externalIdentityLink);
        
        await userRepository.UpdateAsync(user, ct);
    }

    public async Task<UserBlockingInfo> IsUserBlockedAsync(Guid userId, CancellationToken ct = default)
    {
        var blockingMessage = string.Empty;
        var isBlocked = await userBlockQueryService.HasActiveBlocksByUserId(userId, ct);
        if (isBlocked)
        {
            blockingMessage = await userBlockQueryService.GetBlockingMessageByUserIdAsync(userId, ct);
        }

        return new UserBlockingInfo
        {
            IsBlocked = isBlocked,
            Message = blockingMessage
        };
    }
    
    public async Task<UserForClaim> CreateFromExternalAsync(ExternalUser externalUser, CancellationToken ct)
    {
        var userProvider = ExternalIdentityLink.Create(
            externalUser.ProviderType,
            externalUser.ProviderKey,
            externalUser.ExternalLink);
        var fullName = FullName.Create(externalUser.Name, externalUser.Surname);
        var userRole = await roleRepository.GetByRoleNameAsync(UserRoles.User, ct);
        
        var user = User.Create(fullName, userProvider, externalUser.AvatarUrl, [userRole]);

        await userRepository.CreateAsync(user, ct);
        return UserForClaim.FromUser(user);
    }
    
    public async Task<UserForClaim> GetUserForClaimByIdAsync(Guid userId, CancellationToken ct) =>
        await userRepository.GetUserForClaimInfoAsync(userId, ct);
}