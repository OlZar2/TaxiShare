namespace TS.App.PlaceLogic.DTOs;

public record UpdatePlaceData
{
    public Guid Id { get; init; }
    public string? Title { get; init; }
    public CoordinateDto[]? Coordinates { get; init; }
}