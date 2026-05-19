using TS.Domain.RequestDomain.Enums;

namespace TS.App.RequestLogic.DTOs;

public record RequestMainListItem
{
    public required Guid Id { get; init; }

    public required string? StartPlaceTitle { get; init; }
    public required string? EndPlaceTitle { get; init; }
    
    public required DateTime StartDate { get; init; }
    
    public required int FreeSeats { get; init; }
    
    public required RequestType RequestType { get; init; }
    
    public required bool IsDriverSearchFeatureEnabled { get; init; }
}