using TS.Domain.UserDomain.Enums;

namespace TS.IdentityServices.Interfaces;

public interface IIdentityExternalProvidersQueryService
{
    Task<bool> IsExternalProviderBusy(ProviderType providerType, string providerKey, CancellationToken ct);
}