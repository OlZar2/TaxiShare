namespace TS.App.Shared.DTOs;

public class CarInfo
{
    public required Guid Id { get; init; }
    public required string Model { get; init; }
    public required string Brand { get; init; }
}