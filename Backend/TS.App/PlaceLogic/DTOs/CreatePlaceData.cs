namespace TS.App.PlaceLogic.DTOs;

public record CreatePlaceData
{
    public string Title { get; init; }
    public CoordinateDto[] Coordinates { get; init; }
}