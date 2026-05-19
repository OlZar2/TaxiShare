using TS.App.Shared.DTOs;
using TS.Domain.UserDomain.Enums;

namespace TS.App.AuthLogic.DTOs;

public class AuthUserInfo
{
    public required Guid Id { get; init; }
    
    public required string Name { get; init; }
    
    public string? Surname { get; init; }
    
    public required string? ExternalAvatarUrl { get; init; }
    
    public required string? CustomAvatarPath { get; init; }
    
    public required string Role { get; init; }

    public required ProviderType[] ExternalProviders { get; init; }
    
    public CarInfo? Car { get; init; }
    
    public double? RatingAsDriver {get; init; }
    public double? RatingAsPassenger {get; init; }
    public int? DriversReviews {get; init; }
    public int? PassengerReviews {get; init; }
}