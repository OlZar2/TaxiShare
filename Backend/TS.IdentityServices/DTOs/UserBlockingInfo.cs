namespace TS.IdentityServices.DTOs;

public record UserBlockingInfo
{
    public required bool IsBlocked { get; init; }
    
    public required string Message { get; init; }
}