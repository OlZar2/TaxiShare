namespace TS.App.PlaceLogic.DTOs;

public record CoordinateDto
{
    public double Longitude { get; init; }
    public double Latitude  { get; init; }
}