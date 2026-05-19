using TS.Domain.UserDomain.Enums;

namespace TS.IdentityServices.Models;

public record ExternalUser
{
    public ProviderType ProviderType {  get; init; }
    public required string ProviderKey {  get; init; }
    public required string Name {  get; init; }
    public string? Surname {  get; init; }
    public string? AvatarUrl {  get; init; }
    public string? ExternalLink {  get; init; }
}