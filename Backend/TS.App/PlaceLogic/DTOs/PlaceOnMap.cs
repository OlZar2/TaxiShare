namespace TS.App.PlaceLogic.DTOs;

public record PlaceOnMap
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required CoordinateDto[] Coordinates { get; init; }
}