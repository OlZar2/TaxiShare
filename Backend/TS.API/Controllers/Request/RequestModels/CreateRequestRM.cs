using TS.App.PlaceLogic.DTOs;
using TS.Domain.RequestDomain.Enums;

namespace TS.API.Controllers.Request.RequestModels;

public record CreateRequestRM
{ 
    public CoordinateDto? StartCoordinates { get; init; }
    public CoordinateDto? EndCoordinates { get; init; }
    
    public Guid? StartPlaceId { get; init; }
    public Guid? EndPlaceId { get; init; }
    
    public required DateTime StartDate { get; init; }
    
    public required int FreeSeats { get; init; }
    
    public Guid? ImageId { get; init; }
    
    public CarSeat[]? OccupiedSeats { get; init; }
    
    public required RequestType RequestType { get; init; }
    
    public double? DriverPrice { get; init; }
    
    public required bool IsSeatsFeatureEnabled { get; init; }
    public required bool IsDriverSearchFeatureEnabled { get; init; }
} 