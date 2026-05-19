using TS.App.Shared.DTOs;

namespace TS.App.UserLogic.DTOs;

public class UserCommonInfo
{
    public required Guid Id { get; init; }
    
    public required string Name { get; init; }
    
    public string? Surname { get; init; }
    
    public required string? AvatarUrl { get; init; }
    
    public CarInfo? Car { get; init; }
    
    public double? RatingAsDriver { get; init; }
    public int? RidesAsDriver { get; init; }
    
    public double? RatingAsPassenger { get; init; }
    public int? RidesAsPassenger { get; init; }
}