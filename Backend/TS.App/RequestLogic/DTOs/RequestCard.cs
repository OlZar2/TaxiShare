using TS.App.PlaceLogic.DTOs;
using TS.Domain.RequestDomain.Enums;

namespace TS.App.RequestLogic.DTOs;

public record RequestCard
{
    public required Guid Id { get; init; }
    
    public required string? StartPlaceTitle { get; init; }
    public required string? EndPlaceTitle { get; init; }
    
    public CoordinateDto? StartCoordinate { get; init; }
    public CoordinateDto? EndCoordinate { get; init; }
    
    public required DateTime StartDate { get; init; }
    
    public required int FreeSeats { get; init; }
    
    public required CarSeat[]? OccupiedSeatsByParticipants { get; init; }
    public required CarSeat[]? OccupiedSeatsByLeader { get; init; }
    
    public string? ImagePath { get; init; }
    
    public required RequestType RequestType { get; init; }
    
    public double? DriverPrice { get; init; }
    
    public DriverDto? Driver { get; init; }
    
    public required bool IsSeatsFeatureEnabled { get; init; }
    
    public required bool IsDriverSearchFeatureEnabled { get; init; }
    
    public DriverCandidateInfo[]? DriverCandidates { get; init; }
}