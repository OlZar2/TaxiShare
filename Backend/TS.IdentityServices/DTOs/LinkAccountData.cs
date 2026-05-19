using TS.Domain.UserDomain.Enums;

namespace TS.IdentityServices.DTOs;

public record LinkAccountData
{
    public required Guid CurrentUserId { get; init; }
    
    public required string ProviderKey { get; init; }
    
    public required ProviderType ProviderType { get; init; }
    
    public string? Link { get; init; }
}