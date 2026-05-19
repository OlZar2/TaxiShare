using TS.App.PlaceLogic.DTOs;

namespace TS.App.RequestLogic.DTOs;

public record LocationDto
{
    public CoordinateDto Coordinates { get; init; }
    public Guid? PlaceId { get; init; }
}