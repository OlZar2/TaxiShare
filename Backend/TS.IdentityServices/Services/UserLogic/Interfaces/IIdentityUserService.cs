using TS.Domain.UserDomain.Enums;
using TS.IdentityServices.DTOs;
using TS.IdentityServices.Models;

namespace TS.IdentityServices.Services.UserLogic.Interfaces;

public interface IIdentityUserService
{
    Task<UserForClaim?> FindByExternalAsync(
        ProviderType provider,
        string providerKey,
        CancellationToken ct = default);

    Task<UserBlockingInfo> IsUserBlockedAsync(Guid userId, CancellationToken ct = default);

    Task<UserForClaim> CreateFromExternalAsync(ExternalUser externalUser, CancellationToken ct);

    Task<UserForClaim> GetUserForClaimByIdAsync(Guid userId, CancellationToken ct);

    Task LinkAccountAsync(LinkAccountData linkAccountData, CancellationToken ct);
}