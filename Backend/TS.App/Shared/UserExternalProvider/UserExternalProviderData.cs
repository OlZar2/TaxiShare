using TS.Domain.UserDomain.Enums;

namespace TS.App.Shared.UserExternalProvider;

public class UserExternalProviderData
{
    public ProviderType ProviderType { get; init; }
    
    public required string ProviderKey { get; init; }
    
    public string? Link { get; init; }
}